namespace Spread.Domain
{
    /// <summary>How much the gun kicks after one shot, in degrees.</summary>
    [System.Serializable]
    public struct Kick
    {
        public float Right;
        public float Up;

        public Kick(float right, float up)
        {
            Right = right;
            Up = up;
        }
    }

    /// <summary>The numbers of the gun. All of them are ours, not Fortnite's.</summary>
    [System.Serializable]
    public class SpreadSettings
    {
        public float ShotsPerSecond = 6f;

        /// <summary>Degrees the cone opens with each shot. The angle goes from the center to the edge.</summary>
        public float BloomPerShot = 0.6f;

        /// <summary>The cone never gets wider than this.</summary>
        public float MaxConeDegrees = 4f;

        /// <summary>Extra degrees while moving.</summary>
        public float MovingDegrees = 1.5f;

        /// <summary>Seconds without shooting before the gun starts to recover.</summary>
        public float RecoveryDelay = 0.35f;

        /// <summary>Degrees per second the cone closes.</summary>
        public float BloomRecovery = 8f;

        /// <summary>Degrees per second the aim goes back after the recoil.</summary>
        public float RecoilRecovery = 12f;

        /// <summary>Kick of each shot of a burst. After the last one, it repeats. It can be learned.</summary>
        public Kick[] RecoilPattern =
        {
            new Kick(0.000f, 0.875f),
            new Kick(0.125f, 1.000f),
            new Kick(0.250f, 1.000f),
            new Kick(0.375f, 0.875f),
            new Kick(0.500f, 0.750f),
            new Kick(0.625f, 0.500f)
        };

        public int BurstShots = 10;
        public int CloudShots = 500;

        /// <summary>Same seed, same bullets: a take can be repeated.</summary>
        public int Seed = 1234;
    }
}
