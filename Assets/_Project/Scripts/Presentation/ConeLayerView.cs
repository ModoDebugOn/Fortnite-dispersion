using UnityEngine;
using UnityEngine.Rendering;

namespace Spread.Presentation
{
    /// <summary>Layer 4: the cone from the gun to the circle where the bullet can land.</summary>
    public class ConeLayerView : MonoBehaviour
    {
        // It has to use the vertex colors and allow transparency.
        [SerializeField] private Material material;
        [SerializeField] private Color color = new Color(0.16f, 0.83f, 1f);
        [SerializeField] private float fillAlpha = 0.1f;
        [SerializeField] private float rimWidth = 0.04f;
        [SerializeField] private float sideWidth = 0.012f;
        [SerializeField] private int sides = 8;

        private LineRenderer _rim;
        private LineRenderer[] _sides;
        private Mesh _mesh;

        public void Show(Vector3 apex, Vector3[] rim)
        {
            if (_rim == null) Build();

            Lines.Set(_rim, rim);
            for (int i = 0; i < _sides.Length; i++) Lines.Set(_sides[i], apex, rim[i * rim.Length / _sides.Length]);
            FillMesh(apex, rim);
        }

        private void Build()
        {
            _rim = Lines.Create(material, transform, color, rimWidth, true);
            _sides = new LineRenderer[sides];
            for (int i = 0; i < sides; i++) _sides[i] = Lines.Create(material, transform, color, sideWidth, false);

            var fill = new GameObject("Fill", typeof(MeshFilter), typeof(MeshRenderer));
            fill.transform.SetParent(transform, false);
            var look = fill.GetComponent<MeshRenderer>();
            look.sharedMaterial = material;
            look.shadowCastingMode = ShadowCastingMode.Off;
            _mesh = new Mesh();
            fill.GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        // One triangle from the apex to each piece of the rim.
        private void FillMesh(Vector3 apex, Vector3[] rim)
        {
            var points = new Vector3[rim.Length + 1];
            var colors = new Color[points.Length];
            var triangles = new int[rim.Length * 3];

            points[0] = transform.InverseTransformPoint(apex);
            for (int i = 0; i < rim.Length; i++)
            {
                points[i + 1] = transform.InverseTransformPoint(rim[i]);
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = (i + 1) % rim.Length + 1;
            }

            for (int i = 0; i < colors.Length; i++) colors[i] = new Color(color.r, color.g, color.b, fillAlpha);

            _mesh.Clear();
            _mesh.vertices = points;
            _mesh.colors = colors;
            _mesh.triangles = triangles;
            _mesh.RecalculateBounds();
        }

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }
    }
}
