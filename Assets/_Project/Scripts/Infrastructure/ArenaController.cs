using UnityEngine;

namespace Spread.Infrastructure
{
    /// <summary>
    /// The arena: you walk (WASD), jump (Space) and shoot while the others stroll around.
    /// Moving opens the cone, and the recoil pushes the camera.
    /// </summary>
    public class ArenaController : SpreadController
    {
        [SerializeField] private ShoulderCamera shoulderCamera;
        [SerializeField] private PlayerMover player;
        // The target is one of them.
        [SerializeField] private CrowdWalker[] walkers = new CrowdWalker[0];

        private float _time;

        /// <summary>Where the others are in their stroll while scripted.</summary>
        public float CrowdTime { get; set; }

        /// <summary>The others stay wherever the script has put them.</summary>
        public bool FreezeCrowd { get; set; }

        /// <summary>The scripted aim follows this character.</summary>
        public Transform AimTarget { get; set; }

        protected override void Tick(float deltaTime)
        {
            if (Scripted)
            {
                TickScripted(deltaTime);
                return;
            }

            _time += deltaTime;
            MoveWalkers();

            shoulderCamera.ApplyTurn(input.ReadTurn(Time.unscaledDeltaTime));
            Vector2 move = input.ReadMove();
            player.Move(move, input.JumpPressed(), shoulderCamera.Yaw, deltaTime);
            shoulderCamera.Apply(presenter.AimOffset);

            // The rays have to see everybody where they are now.
            Physics.SyncTransforms();
            presenter.BaseAim = shoulderCamera.BaseAim;
            AdvanceGun(deltaTime, move.sqrMagnitude > 0.01f || player.Airborne);
        }

        // The shooter stands still; only the others move and the aim follows its target.
        private void TickScripted(float deltaTime)
        {
            if (!FreezeCrowd)
            {
                _time = CrowdTime;
                MoveWalkers();
            }

            if (AimTarget != null) shoulderCamera.AimAt(AimTarget.position, presenter.AimOffset);
            else shoulderCamera.Apply(presenter.AimOffset);

            Physics.SyncTransforms();
            presenter.BaseAim = shoulderCamera.BaseAim;
            AdvanceGun(deltaTime, false);
        }

        protected override void ResetScene()
        {
            _time = 0f;
            MoveWalkers();
            player.ResetPosition();
            shoulderCamera.ResetAim();
            shoulderCamera.Apply(Vector2.zero);
            presenter.BaseAim = shoulderCamera.BaseAim;
        }

        private void MoveWalkers()
        {
            foreach (CrowdWalker walker in walkers) walker.MoveTo(_time);
        }
    }
}
