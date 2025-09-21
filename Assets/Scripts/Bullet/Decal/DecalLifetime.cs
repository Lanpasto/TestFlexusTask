using UnityEngine;

namespace Bullet.Decal
{
    public class DecalLifetime : MonoBehaviour
    {
        public float lifetime = 30f;
    
        void Start()
        {
            Destroy(gameObject, lifetime);
        }
    }
}