using System;
using System.Numerics;

namespace Spread.Domain
{
    /// <summary>
    /// A random direction inside the cone. Directions are seen from the gun:
    /// x to the right, y up, z forward.
    /// </summary>
    public class ConeScatter
    {
        private const double ToRadians = Math.PI / 180.0;

        private readonly int _seed;
        private Random _random;

        public ConeScatter(int seed)
        {
            _seed = seed;
            Reset();
        }

        public void Reset() => _random = new Random(_seed);

        /// <summary>Every point of the circle is equally likely.</summary>
        public Vector3 Next(float coneDegrees)
        {
            if (coneDegrees <= 0f) return Vector3.UnitZ;

            // The square root stops the points from piling up in the center.
            double radius = Math.Tan(coneDegrees * ToRadians) * Math.Sqrt(_random.NextDouble());
            double angle = _random.NextDouble() * 2.0 * Math.PI;

            var direction = new Vector3(
                (float)(radius * Math.Cos(angle)),
                (float)(radius * Math.Sin(angle)),
                1f);
            return Vector3.Normalize(direction);
        }

        /// <summary>Turns a direction as the recoil has turned the gun (degrees: x right, y up).</summary>
        public static Vector3 Turn(Vector3 direction, Vector2 degrees)
        {
            double pitch = degrees.Y * ToRadians;
            double yaw = degrees.X * ToRadians;

            // First up and down, then left and right.
            double y = direction.Y * Math.Cos(pitch) + direction.Z * Math.Sin(pitch);
            double forward = direction.Z * Math.Cos(pitch) - direction.Y * Math.Sin(pitch);
            double x = direction.X * Math.Cos(yaw) + forward * Math.Sin(yaw);
            double z = forward * Math.Cos(yaw) - direction.X * Math.Sin(yaw);

            return new Vector3((float)x, (float)y, (float)z);
        }
    }
}
