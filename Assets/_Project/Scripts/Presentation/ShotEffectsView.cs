using UnityEngine;

namespace Spread.Presentation
{
    /// <summary>The bullet trace.</summary>
    public class ShotEffectsView : MonoBehaviour
    {
        [SerializeField] private Material tracerMaterial;
        [SerializeField] private float tracerSeconds = 0.07f;
        [SerializeField] private float tracerWidth = 0.025f;

        public void Tracer(Vector3 from, Vector3 to)
        {
            GameObject line = Shapes.Create(PrimitiveType.Cube, tracerMaterial, transform);
            line.transform.position = (from + to) * 0.5f;
            line.transform.rotation = Quaternion.LookRotation(to - from);
            line.transform.localScale = new Vector3(tracerWidth, tracerWidth, Vector3.Distance(from, to));
            Destroy(line, tracerSeconds);
        }
    }
}
