using System;

namespace Spread.Domain
{
    /// <summary>How open the cone is: each shot opens it and resting closes it.</summary>
    public class Bloom
    {
        private readonly SpreadSettings _settings;
        private float _idle;

        public Bloom(SpreadSettings settings) => _settings = settings;

        /// <summary>Degrees added by shooting.</summary>
        public float Degrees { get; private set; }

        /// <summary>From the last shot to fully closed: 0 = just fired, 1 = recovered.</summary>
        public float Recovery
        {
            get
            {
                if (Degrees <= 0f) return 1f;

                // The wait that is left plus the time it takes to close what is still open.
                float left = Math.Max(0f, _settings.RecoveryDelay - _idle) + Degrees / _settings.BloomRecovery;
                return _idle / (_idle + left);
            }
        }

        /// <summary>Where the next bullet can go: 0 means exactly to the center.</summary>
        public float ConeDegrees(bool moving)
        {
            float cone = Degrees + (moving ? _settings.MovingDegrees : 0f);
            return Math.Min(cone, _settings.MaxConeDegrees);
        }

        public void AddShot()
        {
            Degrees = Math.Min(Degrees + _settings.BloomPerShot, _settings.MaxConeDegrees);
            _idle = 0f;
        }

        public void Advance(float deltaTime)
        {
            _idle += deltaTime;
            // Only the time past the delay closes the cone.
            float recovering = Math.Min(deltaTime, _idle - _settings.RecoveryDelay);
            if (recovering > 0f) Degrees = Math.Max(0f, Degrees - _settings.BloomRecovery * recovering);
        }

        public void Reset()
        {
            Degrees = 0f;
            _idle = 0f;
        }
    }
}
