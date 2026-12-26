using System.Collections.Generic;
using UnityEngine;

namespace CinnamonMenu.Classes
{
    public static class RoundedCube
    {
        private const int Steps = 6;
        private static readonly Dictionary<(Vector3, float), Mesh> cache = new Dictionary<(Vector3, float), Mesh>();

        public static void Apply(GameObject cube, Vector3 size, float radius)
        {
            if (!cache.TryGetValue((size, radius), out Mesh mesh) || mesh == null)
            {
                mesh = Build(radius / size.y, radius / size.z);
                cache[(size, radius)] = mesh;
            }

            cube.GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        private static Mesh Build(float ry, float rz)
        {
            List<Vector2> outline = new List<Vector2>();
            Vector2[] corners = { new Vector2(1, 1), new Vector2(-1, 1), new Vector2(-1, -1), new Vector2(1, -1) };

            for (int c = 0; c < 4; c++)
            {
                for (int i = 0; i <= Steps; i++)
                {
                    float angle = (c * 90f + i * 90f / Steps) * Mathf.Deg2Rad;
                    outline.Add(new Vector2(
                        corners[c].x * (0.5f - ry) + Mathf.Cos(angle) * ry,
                        corners[c].y * (0.5f - rz) + Mathf.Sin(angle) * rz));
                }
            }

            int count = outline.Count;
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();

            foreach (float x in new[] { 0.5f, -0.5f })
            {
                int center = vertices.Count;
                vertices.Add(new Vector3(x, 0f, 0f));
                foreach (Vector2 point in outline)
                    vertices.Add(new Vector3(x, point.x, point.y));

                for (int i = 0; i < count; i++)
                {
                    int a = center + 1 + i;
                    int b = center + 1 + (i + 1) % count;
                    triangles.Add(center);
                    triangles.Add(x > 0f ? a : b);
                    triangles.Add(x > 0f ? b : a);
                }
            }

            int side = vertices.Count;
            foreach (Vector2 point in outline)
            {
                vertices.Add(new Vector3(0.5f, point.x, point.y));
                vertices.Add(new Vector3(-0.5f, point.x, point.y));
            }

            for (int i = 0; i < count; i++)
            {
                int front = side + i * 2;
                int next = side + (i + 1) % count * 2;
                triangles.AddRange(new[] { front, front + 1, next + 1, front, next + 1, next });
            }

            Vector2[] uv = new Vector2[vertices.Count];
            for (int i = 0; i < uv.Length; i++)
                uv[i] = new Vector2(vertices[i].y + 0.5f, vertices[i].z + 0.5f);

            Mesh mesh = new Mesh();
            mesh.hideFlags = HideFlags.HideAndDontSave;
            mesh.SetVertices(vertices);
            mesh.uv = uv;
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
