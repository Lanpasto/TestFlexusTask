using UnityEngine;

namespace Cannon
{
    public class Projectile : MonoBehaviour
    {
        public float speed = 20f;
        public float gravity = -9.81f;
        public int maxBounces = 2;
        public GameObject impactEffectPrefab;

        [Header("Decal")]
        public RenderTexture decalTexture;
        public Material decalDrawMaterial;
        public float decalSize = 0.05f;
        public Color decalColor = Color.black;

        private Vector3 _velocity;
        private int _bounces = 0;

        void Start()
        {
            // Використовуємо початкову швидкість, яка буде встановлена через SetDirection
            if (_velocity == Vector3.zero)
                _velocity = transform.forward * speed;
        }

        void Update()
        {
            _velocity.y += gravity * Time.deltaTime;

            Vector3 move = _velocity * Time.deltaTime;
            if (Physics.Raycast(transform.position, _velocity.normalized, out RaycastHit hit, move.magnitude))
            {
                transform.position = hit.point;
                HandleCollision(hit);
            }
            else
            {
                transform.position += move;
            }

            // Орієнтуємо снаряд за напрямком руху
            if (_velocity != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(_velocity.normalized);
        }

        void HandleCollision(RaycastHit hit)
        {
            LeaveDecal(hit);

            _bounces++;
            if (_bounces >= maxBounces)
            {
                Explode(hit.point);
                return;
            }

            Vector3 reflectDir = Vector3.Reflect(_velocity, hit.normal);
            _velocity = reflectDir.normalized * speed;
        }

        void LeaveDecal(RaycastHit hit)
        {
            if (decalTexture == null || decalDrawMaterial == null) return;

            Vector2 uv = hit.textureCoord;
            decalDrawMaterial.SetVector("_HitUV", new Vector4(uv.x, uv.y, 0, 0));
            decalDrawMaterial.SetFloat("_Size", decalSize);
            decalDrawMaterial.SetColor("_Color", decalColor);

            RenderTexture.active = decalTexture;
            Graphics.Blit(null, decalTexture, decalDrawMaterial);
            RenderTexture.active = null;
        }

        public void SetDirection(Vector3 dir)
        {
            _velocity = dir.normalized * speed;
        }

        void Explode(Vector3 position)
        {
            if (impactEffectPrefab != null)
                Instantiate(impactEffectPrefab, position, Quaternion.identity);

            Destroy(gameObject);
        }
    }
}