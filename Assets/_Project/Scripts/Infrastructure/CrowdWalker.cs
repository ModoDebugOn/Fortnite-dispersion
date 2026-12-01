using UnityEngine;

namespace Spread.Infrastructure
{
    /// <summary>
    /// A character strolling around its starting spot with little hops.
    /// The position depends only on the time, so every take is identical.
    /// </summary>
    public class CrowdWalker : MonoBehaviour
    {
        [SerializeField] private int seed;
        [SerializeField] private float radius = 4f;
        [SerializeField] private float speed = 2f;
        [SerializeField] private float hopHeight = 0.5f;
        [SerializeField] private float hopsPerSecond = 1.5f;

        private const int Points = 6;
        private Vector3[] _route;
        private float _length;

        private void Awake() => BuildRoute();

        // A closed loop of random points; the same seed always gives the same loop.
        private void BuildRoute()
        {
            var random = new System.Random(seed);
            _route = new Vector3[Points];
            _route[0] = transform.position;
            for (int i = 1; i < Points; i++)
            {
                float x = (float)random.NextDouble() * 2f - 1f;
                float z = (float)random.NextDouble() * 2f - 1f;
                _route[i] = _route[0] + new Vector3(x, 0f, z) * radius;
            }

            _length = 0f;
            for (int i = 0; i < Points; i++) _length += Vector3.Distance(_route[i], _route[(i + 1) % Points]);
        }

        public void MoveTo(float time)
        {
            if (_route == null) BuildRoute();

            float left = Mathf.Repeat(time * speed, _length);
            for (int i = 0; i < Points; i++)
            {
                Vector3 from = _route[i];
                Vector3 to = _route[(i + 1) % Points];
                float side = Vector3.Distance(from, to);
                if (left > side)
                {
                    left -= side;
                    continue;
                }

                float hop = Mathf.Abs(Mathf.Sin(time * hopsPerSecond * Mathf.PI + seed)) * hopHeight;
                transform.position = Vector3.Lerp(from, to, left / side) + Vector3.up * hop;
                if (side > 0.01f) transform.rotation = Quaternion.LookRotation(to - from);
                return;
            }
        }
    }
}
