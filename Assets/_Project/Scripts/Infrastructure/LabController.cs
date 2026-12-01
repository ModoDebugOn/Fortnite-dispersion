using UnityEngine;
using UnityEngine.InputSystem;

namespace Spread.Infrastructure
{
    /// <summary>
    /// The shooting gallery: the shooter stands still and the camera only turns a little.
    /// Key C: correct the recoil, moving the aim down exactly what the gun climbs.
    /// </summary>
    public class LabController : SpreadController
    {
        [SerializeField] private Camera view;
        [SerializeField] private float maxTurn = 12f;

        private Quaternion _startAim;
        private Vector2 _turn;
        private bool _correcting;

        protected override void Start()
        {
            _startAim = view.transform.rotation;
            base.Start();
            SetCorrecting(false);
        }

        /// <summary>A perfect and repeatable hand against the recoil. It cannot do anything about the bloom.</summary>
        public void SetCorrecting(bool on)
        {
            _correcting = on;
            presenter.ShowCorrecting(on);
        }

        protected override void Tick(float deltaTime)
        {
            Aim(Scripted ? Vector2.zero : input.ReadTurn(Time.unscaledDeltaTime));
            // Nobody moves in the gallery.
            AdvanceGun(deltaTime, false);
        }

        protected override void ResetScene()
        {
            _turn = Vector2.zero;
            view.transform.rotation = _startAim;
        }

        protected override void ReadSceneKeys(Keyboard keys)
        {
            if (keys.cKey.wasPressedThisFrame) SetCorrecting(!_correcting);
        }

        private void Aim(Vector2 turn)
        {
            _turn.x = Mathf.Clamp(_turn.x + turn.x, -maxTurn, maxTurn);
            _turn.y = Mathf.Clamp(_turn.y + turn.y, -maxTurn, maxTurn);

            Vector2 aim = _correcting ? _turn - presenter.AimOffset : _turn;
            // Turn left and right around the world, up and down around the camera.
            Vector3 start = _startAim.eulerAngles;
            view.transform.rotation = Quaternion.Euler(start.x - aim.y, start.y + aim.x, 0f);
        }
    }
}
