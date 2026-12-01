using System;
using System.Numerics;
using Spread.Domain;

namespace Spread.Application
{
    /// <summary>The gun: fire rate, bursts, and where each bullet goes.</summary>
    public class SpreadSession
    {
        private const float Tolerance = 0.0001f;
        private const float MaxBloomPerShot = 2f;

        private readonly SpreadSettings _settings;
        private readonly ISpreadOutput _output;
        private readonly Bloom _bloom;
        private readonly Recoil _recoil;
        private readonly ConeScatter _scatter;

        private float _cooldown;
        private int _burstLeft;
        private bool _moving;

        public SpreadSession(SpreadSettings settings, ISpreadOutput output)
        {
            _settings = settings;
            _output = output;
            _bloom = new Bloom(settings);
            _recoil = new Recoil(settings);
            _scatter = new ConeScatter(settings.Seed);
        }

        public FireMode Mode { get; private set; } = FireMode.Bloom;

        /// <summary>Call once per frame.</summary>
        /// <param name="trigger">True while the trigger is held.</param>
        public void Advance(float deltaTime, bool trigger, bool moving)
        {
            _moving = moving;
            _bloom.Advance(deltaTime);
            _recoil.Advance(deltaTime);

            _cooldown -= deltaTime;
            if (_cooldown <= Tolerance)
            {
                if (trigger || _burstLeft > 0)
                {
                    Fire();
                    if (_burstLeft > 0) _burstLeft--;
                    // While the trigger stays held, what was left over counts for the next shot, so
                    // the rate does not drift. After a pause the gun was already ready: nothing is left over.
                    float leftOver = _cooldown > -deltaTime + Tolerance ? _cooldown : 0f;
                    _cooldown = leftOver + 1f / _settings.ShotsPerSecond;
                }
                else
                {
                    _cooldown = 0f;
                }
            }

            Show();
        }

        /// <summary>Shoots a few bullets on its own, at the normal rate.</summary>
        public void StartBurst() => _burstLeft = _settings.BurstShots;

        /// <summary>One shot right now, without waiting for the fire rate.</summary>
        public void FireNow()
        {
            Fire();
            Show();
        }

        /// <summary>Draws many bullets at once with the cone fully open. The gun does not change.</summary>
        public void FireCloud()
        {
            float cone = Mode.HasBloom() ? _settings.MaxConeDegrees : 0f;
            var shots = new ShotData[_settings.CloudShots];
            for (int i = 0; i < shots.Length; i++) shots[i] = NewShot(cone);
            _output.CloudFired(shots);
        }

        public void SetMode(FireMode mode)
        {
            Mode = mode;
            Clear();
        }

        /// <summary>Changes how much each shot opens the cone.</summary>
        public void ChangeBloomPerShot(float degrees)
        {
            _settings.BloomPerShot = Math.Max(0f, Math.Min(_settings.BloomPerShot + degrees, MaxBloomPerShot));
            Show();
        }

        /// <summary>Back to the start: the same bullets will come out again.</summary>
        public void Clear()
        {
            _bloom.Reset();
            _recoil.Reset();
            _scatter.Reset();
            _cooldown = 0f;
            _burstLeft = 0;
            _output.Cleared();
            Show();
        }

        private void Fire()
        {
            _output.ShotFired(NewShot(NextCone()));

            // The shot leaves first; then the gun opens and kicks.
            if (Mode.HasBloom()) _bloom.AddShot();
            if (Mode.HasRecoil()) _recoil.AddShot();
        }

        private float NextCone() => Mode.HasBloom() ? _bloom.ConeDegrees(_moving) : 0f;

        private ShotData NewShot(float cone)
        {
            Vector2 offset = _recoil.Offset;
            return new ShotData
            {
                Direction = ConeScatter.Turn(_scatter.Next(cone), offset),
                AimDirection = ConeScatter.Turn(Vector3.UnitZ, offset),
                ConeDegrees = cone
            };
        }

        private void Show()
        {
            float cone = NextCone();
            _output.Show(new SpreadState
            {
                Mode = (int)Mode,
                ConeDegrees = cone,
                MaxConeDegrees = _settings.MaxConeDegrees,
                BloomPerShot = _settings.BloomPerShot,
                NextShotExact = cone <= 0f,
                Recovery = _bloom.Recovery,
                AimOffset = _recoil.Offset,
                BurstLeft = _burstLeft
            });
        }
    }
}
