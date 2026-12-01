using UnityEngine;

namespace Spread.Infrastructure
{
    /// <summary>Camera over the shoulder that follows the player. The recoil pushes it, as in a game.</summary>
    public class ShoulderCamera : MonoBehaviour
    {
        [SerializeField] private Transform playerBody;
        [SerializeField] private float startYaw;
        [SerializeField] private float startPitch = -3f;
        [SerializeField] private float maxPitch = 30f;
        [SerializeField] private float pivotHeight = 1f;
        [SerializeField] private Vector3 offset = new Vector3(0.8f, 0.6f, -4.5f);

        private float _yaw;
        private float _pitch;

        public float Yaw => _yaw;

        /// <summary>Where the player aims, before the recoil.</summary>
        public Quaternion BaseAim => Quaternion.Euler(-_pitch, _yaw, 0f);

        /// <summary>The point of the player the camera hangs from.</summary>
        public Vector3 Pivot => playerBody.position + Vector3.up * pivotHeight;

        public void ResetAim()
        {
            _yaw = startYaw;
            _pitch = startPitch;
        }

        /// <param name="turn">Degrees: x to the right, y up.</param>
        public void ApplyTurn(Vector2 turn)
        {
            _yaw = Mathf.Repeat(_yaw + turn.x, 360f);
            _pitch = Mathf.Clamp(_pitch + turn.y, -maxPitch, maxPitch);
        }

        /// <summary>Turns until the aim, before the recoil, points at that spot.</summary>
        public void AimAt(Vector3 point, Vector2 recoil)
        {
            // The camera moves as it turns, so it takes a few tries.
            for (int i = 0; i < 6; i++)
            {
                Apply(Vector2.zero);
                Vector3 to = (point - transform.position).normalized;
                _yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
                _pitch = Mathf.Asin(to.y) * Mathf.Rad2Deg;
            }

            Apply(recoil);
        }

        /// <summary>Call after the player moves.</summary>
        /// <param name="recoil">Degrees the gun has been pushed: x to the right, y up.</param>
        public void Apply(Vector2 recoil)
        {
            // In Unity a positive X rotation looks down.
            Quaternion rotation = BaseAim * Quaternion.Euler(-recoil.y, recoil.x, 0f);
            transform.rotation = rotation;
            playerBody.rotation = Quaternion.Euler(0f, _yaw, 0f);

            Vector3 wanted = Pivot + rotation * offset;
            // Do not go through walls. The characters are on the "Ignore Raycast" layer or move around.
            if (Physics.Linecast(Pivot, wanted, out RaycastHit hit, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<CrowdWalker>() == null)
                wanted = Vector3.Lerp(Pivot, hit.point, 0.9f);
            transform.position = wanted;
        }
    }
}
