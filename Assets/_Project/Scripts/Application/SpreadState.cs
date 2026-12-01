using System.Numerics;

namespace Spread.Application
{
    /// <summary>One bullet. Directions are seen from the gun before any recoil: x right, y up, z forward.</summary>
    public struct ShotData
    {
        public Vector3 Direction;

        /// <summary>Where the crosshair was pointing when it left.</summary>
        public Vector3 AimDirection;

        /// <summary>Cone it was drawn from, in degrees.</summary>
        public float ConeDegrees;
    }

    /// <summary>The gun as it is now, to be drawn.</summary>
    public struct SpreadState
    {
        /// <summary>0 = no spread, 1 = bloom, 2 = recoil, 3 = both (keys F1 to F4).</summary>
        public int Mode;

        /// <summary>Where the next bullet can go.</summary>
        public float ConeDegrees;
        public float MaxConeDegrees;
        public float BloomPerShot;

        /// <summary>True if the next bullet goes exactly to the center.</summary>
        public bool NextShotExact;

        /// <summary>From the last shot to fully closed: 0 = just fired, 1 = recovered.</summary>
        public float Recovery;

        /// <summary>How far the recoil has pushed the aim, in degrees: x right, y up.</summary>
        public Vector2 AimOffset;

        /// <summary>Shots left of an automatic burst.</summary>
        public int BurstLeft;
    }
}
