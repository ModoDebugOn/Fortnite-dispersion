using System;
using System.Numerics;

namespace Spread.Domain
{
    /// <summary>The aim climbing with a fixed pattern, with no luck involved.</summary>
    public class Recoil
    {
        private readonly SpreadSettings _settings;
        private float _idle;
        private int _shot;

        public Recoil(SpreadSettings settings) => _settings = settings;

        /// <summary>How far the aim has been pushed, in degrees: x to the right, y up.</summary>
        public Vector2 Offset { get; private set; }

        public void AddShot()
        {
            Kick[] pattern = _settings.RecoilPattern;
            if (pattern.Length == 0) return;

            Kick kick = pattern[Math.Min(_shot, pattern.Length - 1)];
            Offset += new Vector2(kick.Right, kick.Up);
            _shot++;
            _idle = 0f;
        }

        public void Advance(float deltaTime)
        {
            _idle += deltaTime;
            float recovering = Math.Min(deltaTime, _idle - _settings.RecoveryDelay);
            if (recovering <= 0f) return;

            // The pattern starts again and the aim goes back in a straight line.
            _shot = 0;
            float length = Offset.Length();
            float left = length - _settings.RecoilRecovery * recovering;
            Offset = left > 0f ? Offset * (left / length) : Vector2.Zero;
        }

        public void Reset()
        {
            Offset = Vector2.Zero;
            _shot = 0;
            _idle = 0f;
        }
    }
}
