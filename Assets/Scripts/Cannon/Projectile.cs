using UnityEngine;

namespace Cannon
{
    public class Projectile : MonoBehaviour  // ВИПРАВЛЕНО: MonoBehaviour замість BasePool
    {
        public float speed = 20f;
        public float gravity = -9.81f;
        public GameObject impactEffectPrefab;
        
        [Header("Ricochet Settings")]
        public float ricochetDamping = 0.7f;  
        public float minRicochetSpeed = 2f;   

        [Header("Decal")]
        public RenderTexture decalTexture;
        public Material decalDrawMaterial;
        public float decalSize = 0.05f;
        public Color decalColor = Color.black;

        private Vector3 _velocity;
        private bool _hasRicocheted = false;  
        private bool _isFromPool = false;     

        void Start()
        {
            if (_velocity == Vector3.zero)
                _velocity = transform.forward * speed;
        }

        void Update()
        {
            _velocity.y += gravity * Time.deltaTime;
            Vector3 move = _velocity * Time.deltaTime;
            
            float radius = GetComponent<SphereCollider>()?.radius ?? 0.05f;
            if (Physics.SphereCast(transform.position, radius, _velocity.normalized, out RaycastHit hit, move.magnitude))
            {
                transform.position = hit.point - _velocity.normalized * radius;
                HandleCollision(hit);
            }
            else
            {
                transform.position += move;
            }

            if (_velocity != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(_velocity.normalized);
                
            // ВИПРАВЛЕНО: перевірка на падіння занадто низько
            if (transform.position.y < -50f)
            {
                if (_isFromPool && ProjectilePool.Instance != null)
                {
                    ProjectilePool.Instance.ReturnObject(gameObject);
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }

        void HandleCollision(RaycastHit hit)
        {
            LeaveDecal(hit);

            if (!_hasRicocheted && _velocity.magnitude >= minRicochetSpeed)
            {
                Vector3 reflectDir = Vector3.Reflect(_velocity.normalized, hit.normal);
                float currentSpeed = _velocity.magnitude * ricochetDamping;
                _velocity = reflectDir * currentSpeed;
                _hasRicocheted = true;
                
                transform.position = hit.point + hit.normal * 0.1f;
            }
            else
            {
                Explode(hit.point);
            }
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

        public void ResetProjectile()
        {
            _velocity = Vector3.zero;
            _hasRicocheted = false;
            _isFromPool = true;
        }

        void Explode(Vector3 position)
        {
            if (impactEffectPrefab != null)
            {
                if (EffectPool.Instance != null)
                {
                    EffectPool.Instance.PlayEffect(impactEffectPrefab, position);
                }
                else
                {
                    Instantiate(impactEffectPrefab, position, Quaternion.identity);
                }
            }

            if (_isFromPool && ProjectilePool.Instance != null)
            {
                ProjectilePool.Instance.ReturnObject(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}