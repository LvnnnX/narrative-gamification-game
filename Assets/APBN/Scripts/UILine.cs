using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    public class UILine : Graphic
    {
        public Vector2 start;
        public Vector2 end;
        public float thickness = 6f;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var direction = (end - start).normalized;
            var normal = new Vector2(-direction.y, direction.x) * thickness * 0.5f;
            AddVert(vh, start - normal);
            AddVert(vh, start + normal);
            AddVert(vh, end + normal);
            AddVert(vh, end - normal);
            vh.AddTriangle(0, 1, 2);
            vh.AddTriangle(2, 3, 0);
        }

        private void AddVert(VertexHelper vh, Vector2 position)
        {
            vh.AddVert(position, color, Vector2.zero);
        }
    }
}
