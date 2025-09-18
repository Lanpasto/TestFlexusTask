using UnityEngine;

namespace Bullet
{
    [RequireComponent(typeof(Transform))]
    public class ProjectileMeshGenerator : MonoBehaviour
    {
        public float radius = 0.1f;
        public int segments = 16;
        public int rings = 16;
        public Material material;

        void Awake()
        {
            MeshFilter mf = GetComponent<MeshFilter>();
            if (mf == null)
                mf = gameObject.AddComponent<MeshFilter>();

            MeshRenderer mr = GetComponent<MeshRenderer>();
            if (mr == null)
                mr = gameObject.AddComponent<MeshRenderer>();

            if (material != null)
                mr.material = material;
            else
                mr.material = new Material(Shader.Find("Standard"));

            Mesh mesh = new MeshGenerator().BuildUVSphere(radius, segments, rings);
            mf.mesh = mesh;
            
            SphereCollider col = GetComponent<SphereCollider>();
            if (col == null)
            {
                col = gameObject.AddComponent<SphereCollider>();
                col.radius = radius;
                col.isTrigger = true;
            }
        }
    }
}