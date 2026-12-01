using System.Collections.Generic;
using System.Globalization;
using Spread.Application;
using Spread.Presentation;
using UnityEngine;
using Num = System.Numerics;

namespace Spread.Infrastructure
{
    /// <summary>Finds where each bullet lands and pushes everything to the views.</summary>
    public class SpreadPresenter : MonoBehaviour, ISpreadOutput
    {
        [SerializeField] private Camera view;
        [SerializeField] private Transform muzzle;
        [SerializeField] private CrosshairView crosshair;
        [SerializeField] private ShotEffectsView effects;
        [SerializeField] private ImpactMarksView marks;
        [SerializeField] private HudView hud;
        // Optional: only the gallery counts the hits.
        [SerializeField] private ScoreView score;
        [SerializeField] private float range = 100f;
        // With a camera behind a moving player, bullets start counting at the player, not at the camera.
        [SerializeField] private Transform shooter;
        // True when the recoil moves the camera: then the crosshair stays in the middle.
        [SerializeField] private bool cameraKicks;

        [Header("Debug layers")]
        [SerializeField] private ConeLayerView coneLayer;
        [SerializeField] private ShotsLayerView shotsLayer;
        [SerializeField] private CloudLayerView cloudLayer;
        [SerializeField] private GunStateLayerView stateLayer;
        // Everybody who can be hit. The circles are drawn on the one closest to the crosshair.
        [SerializeField] private Transform[] targets = new Transform[0];
        // The circles are drawn this far in front of the target, so it does not hide them.
        [SerializeField] private float circleInFront = 0.55f;
        [SerializeField] private float minCircleDistance = 5f;
        [SerializeField] private int circlePoints = 48;

        private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-ES");
        private static readonly string[] ModeNames =
        {
            "F1 · Sin dispersión",
            "F2 · Bloom",
            "F3 · Retroceso",
            "F4 · Bloom + retroceso"
        };

        private Vector3[] _rim;
        private Vector3[] _maxRim;
        private int _shots;
        private int _hits;

        /// <summary>Where the gun points before the recoil. Null: wherever the camera looks.</summary>
        public Quaternion? BaseAim { get; set; }

        /// <summary>How far the recoil has pushed the aim, in degrees: x right, y up.</summary>
        public Vector2 AimOffset { get; private set; }

        private Quaternion Aim => BaseAim ?? view.transform.rotation;

        public void ShotFired(ShotData shot)
        {
            Vector3 point = Land(shot, out bool hitTarget);
            effects.Tracer(muzzle.position, point);
            shotsLayer.Add(muzzle.position, point, hitTarget);

            _shots++;
            if (hitTarget) _hits++;
            ShowScore();
        }

        public void CloudFired(IReadOnlyList<ShotData> shots)
        {
            foreach (ShotData shot in shots) Land(shot, out _);
        }

        public void Cleared()
        {
            marks.Clear();
            shotsLayer.Clear();
            cloudLayer.Clear();
            _shots = 0;
            _hits = 0;
            ShowScore();
        }

        public void ToggleText() => hud.ToggleVisible();

        public void ShowCorrecting(bool on)
        {
            if (score != null) score.ShowCorrecting(on);
        }

        private void ShowScore()
        {
            if (score != null) score.Show(_hits, _shots);
        }

        public void Show(SpreadState state)
        {
            AimOffset = new Vector2(state.AimOffset.X, state.AimOffset.Y);
            // Where the gun points, pushed up and to the side by the recoil.
            Quaternion aim = Aim * Quaternion.Euler(-AimOffset.y, AimOffset.x, 0f);

            Vector3 onScreen = cameraKicks
                ? new Vector3(0.5f, 0.5f)
                : view.WorldToViewportPoint(view.transform.position + aim * Vector3.forward * 10f);
            // Half the screen height is tan(fov / 2) at distance 1.
            float radius = 0.5f * Mathf.Tan(state.ConeDegrees * Mathf.Deg2Rad)
                                / Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);
            crosshair.Show(onScreen, radius);

            FillCircle(ref _rim, aim, state.ConeDegrees);
            coneLayer.Show(muzzle.position, _rim);
            // Only the bloom modes (1 and 3) have a circle that can be filled.
            FillCircle(ref _maxRim, aim, state.Mode % 2 == 1 ? state.MaxConeDegrees : 0f);
            cloudLayer.ShowLimit(_maxRim);
            stateLayer.Show(state.ConeDegrees, state.MaxConeDegrees, state.NextShotExact, state.Recovery);

            string opening = state.BloomPerShot.ToString("0.0", Spanish);
            hud.Show(
                ModeNames[state.Mode],
                $"Cada disparo abre {opening}°\nModelo y cifras nuestros, no los de Fortnite");
        }

        /// <summary>The edge of a cone, cut by a plane facing the gun just in front of the target.</summary>
        private void FillCircle(ref Vector3[] points, Quaternion aim, float coneDegrees)
        {
            if (points == null) points = new Vector3[circlePoints];

            Vector3 from = view.transform.position;
            Vector3 forward = Aim * Vector3.forward;
            Vector3 aimed = ClosestToCrosshair(from, aim * Vector3.forward);
            float depth = Mathf.Max(minCircleDistance, Vector3.Dot(aimed - from, forward) - circleInFront);
            var plane = new Plane(-forward, from + forward * depth);

            float radius = Mathf.Tan(coneDegrees * Mathf.Deg2Rad);
            for (int i = 0; i < points.Length; i++)
            {
                float angle = i * 2f * Mathf.PI / points.Length;
                var edge = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 1f);
                var ray = new Ray(from, aim * edge);
                plane.Raycast(ray, out float distance);
                points[i] = ray.GetPoint(distance);
            }
        }

        private Vector3 ClosestToCrosshair(Vector3 from, Vector3 aim)
        {
            Vector3 best = from + aim * minCircleDistance;
            float bestAngle = float.MaxValue;
            foreach (Transform target in targets)
            {
                float angle = Vector3.Angle(aim, target.position - from);
                if (angle >= bestAngle) continue;

                bestAngle = angle;
                best = target.position;
            }

            return best;
        }

        /// <summary>The character the collider belongs to, or null if it is scenery.</summary>
        private Transform CharacterOf(Transform hit)
        {
            foreach (Transform target in targets)
                if (hit.IsChildOf(target))
                    return target;
            return null;
        }

        /// <summary>Marks the surface the bullet reaches.</summary>
        private Vector3 Land(ShotData shot, out bool hitTarget)
        {
            hitTarget = false;
            Vector3 from = view.transform.position;
            Vector3 direction = Aim * ToUnity(shot.Direction);
            // Whatever is between the camera and the player does not stop the bullet.
            if (shooter != null)
                from += direction * Mathf.Max(0f, Vector3.Dot(shooter.position - from, direction));

            if (!Physics.Raycast(from, direction, out RaycastHit hit, range, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore)) return from + direction * range;

            Transform character = CharacterOf(hit.transform);
            hitTarget = character != null;
            marks.Add(hit.point, hit.normal, character);
            cloudLayer.Add(hit.point, hit.normal, character);
            return hit.point;
        }

        private static Vector3 ToUnity(Num.Vector3 v) => new Vector3(v.X, v.Y, v.Z);
    }
}
