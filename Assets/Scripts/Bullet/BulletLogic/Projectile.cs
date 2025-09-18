using Bullet.Decal;
using Cannon;
using Pool;
using UnityEngine;

namespace Bullet.BulletLogic
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private GameObject impactEffectPrefab;

        [Header("Ricochet Settings")]
        [SerializeField] private float ricochetDamping = 0.7f;
        [SerializeField] private float minRicochetSpeed = 2f;

        private Vector3 _baseVelocity; 
        private float _speedMultiplier = 1f; 
        private float _timeElapsed = 0f; 
        private Vector3 _startPosition;
        private Vector3 _startVelocity;
        private bool _hasRicocheted = false;
        private bool _isFromPool = false;

        void Update()
        {
            _timeElapsed += Time.deltaTime * _speedMultiplier;
        
            Vector3 targetPosition = CalculatePositionAtTime(_startPosition, _startVelocity, _timeElapsed);
        
            Vector3 direction = (targetPosition - transform.position).normalized;
            float distance = Vector3.Distance(transform.position, targetPosition);
        
            float radius = GetComponent<SphereCollider>()?.radius ?? 0.05f;
            if (Physics.SphereCast(transform.position, radius, direction, out RaycastHit hit, distance))
            {
                transform.position = hit.point - direction * radius;
                HandleCollision(hit);
                return;
            }
        
            transform.position = targetPosition;
        
            Vector3 currentVelocity = CalculateVelocityAtTime(_startVelocity, _timeElapsed);
            if (currentVelocity != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(currentVelocity.normalized);

            if (transform.position.y < -50f)
            {
                if (_isFromPool && ProjectilePool.Instance != null)
                    ProjectilePool.Instance.ReturnObject(gameObject);
                else
                    Destroy(gameObject);
            }
        }
    
        public void ResetProjectile()
        {
            _baseVelocity = Vector3.zero;
            _startVelocity = Vector3.zero;
            _speedMultiplier = 1f;
            _timeElapsed = 0f;
            _hasRicocheted = false;
            _isFromPool = true;
        }
        public void SetDirection(Vector3 dir) 
        {
            _baseVelocity = dir;
            _startVelocity = dir;
            _startPosition = transform.position;
            _timeElapsed = 0f;
        }
    
        public void SetSpeedMultiplier(float multiplier) 
        {
            _speedMultiplier = multiplier;
        }
    
        private void HandleCollision(RaycastHit hit)
        {
            Vector3 currentVelocity = CalculateVelocityAtTime(_startVelocity, _timeElapsed);
        
            if (!_hasRicocheted && currentVelocity.magnitude >= minRicochetSpeed)
            {
                _startPosition = hit.point + hit.normal * 0.1f;
                _startVelocity = Vector3.Reflect(currentVelocity.normalized, hit.normal) * (currentVelocity.magnitude * ricochetDamping);
                _timeElapsed = 0f;
                _hasRicocheted = true;
                transform.position = _startPosition;
            }
            else
            {
                var decalHandler = FindObjectOfType<ProjectileDecalHandler>();
                if (decalHandler != null)
                    decalHandler.DrawDecal(hit.point, hit.normal);

                Explode(hit.point);
            }
        }
        private Vector3 CalculatePositionAtTime(Vector3 startPos, Vector3 startVel, float time)
        {
            Vector3 gravityAccel = new Vector3(0, gravity, 0);
            return startPos + startVel * time + 0.5f * gravityAccel * time * time;
        }

        private Vector3 CalculateVelocityAtTime(Vector3 startVel, float time)
        {
            Vector3 gravityAccel = new Vector3(0, gravity, 0);
            return startVel + gravityAccel * time;
        }
        private void Explode(Vector3 position)
        {
            if (impactEffectPrefab != null)
            {
                if (EffectPool.Instance != null)
                    EffectPool.Instance.PlayEffect(impactEffectPrefab, position);
                else
                    Instantiate(impactEffectPrefab, position, Quaternion.identity);
            }

            if (_isFromPool && ProjectilePool.Instance != null)
                ProjectilePool.Instance.ReturnObject(gameObject);
            else
                Destroy(gameObject);
        }
    }
}