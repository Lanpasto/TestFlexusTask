using UnityEngine;

namespace Bullet.BulletLogic
{
    [RequireComponent(typeof(Transform))]
    public class ProjectileMeshGenerator : MonoBehaviour
    {
        [SerializeField]private float radius = 0.1f;
        [SerializeField]private int segments = 16;
        [SerializeField]private int rings = 16;
        [SerializeField]private Material material;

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
