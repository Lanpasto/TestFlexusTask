using UnityEngine;

namespace Bullet
{
    public class MeshGenerator
    {
        public Mesh BuildUVSphere(float radius, int segments, int rings)
        {
            int vertexCount = (rings + 1) * (segments + 1);
            Vector3[] vertices = new Vector3[vertexCount];
            Vector2[] uv = new Vector2[vertexCount];
            Vector3[] normals = new Vector3[vertexCount];

            int index = 0;
            for (int ring = 0; ring <= rings; ring++)
            {
                float phi = Mathf.PI * ring / rings;
                for (int segment = 0; segment <= segments; segment++)
                {
                    float theta = 2.0f * Mathf.PI * segment / segments;

                    float x = radius * Mathf.Sin(phi) * Mathf.Cos(theta);
                    float y = radius * Mathf.Cos(phi);
                    float z = radius * Mathf.Sin(phi) * Mathf.Sin(theta);

                    vertices[index] = new Vector3(x, y, z);
                    normals[index] = vertices[index].normalized;
                    uv[index] = new Vector2((float)segment / segments, (float)ring / rings);
                    index++;
                }
            }

            int[] triangles = new int[rings * segments * 6];
            int triIndex = 0;

            for (int ring = 0; ring < rings; ring++)
            {
                for (int segment = 0; segment < segments; segment++)
                {
                    int current = ring * (segments + 1) + segment;
                    int next = current + segments + 1;

                    triangles[triIndex++] = current;
                    triangles[triIndex++] = next;
                    triangles[triIndex++] = current + 1;

                    triangles[triIndex++] = current + 1;
                    triangles[triIndex++] = next;
                    triangles[triIndex++] = next + 1;
                }
            }

            Mesh mesh = new Mesh();
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.normals = normals;
            mesh.uv = uv;

            return mesh;
        }
    }
}
