using Bullet.BulletLogic;
using Mics;
using Pool;
using UnityEngine;

namespace Cannon
{
    public class CannonSetup : MonoBehaviour
    {
        [Header("Settings Cannon")] [SerializeField]
        private Transform barrelPivot;

        [SerializeField] private float rotationSpeed = 30f;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private CameraShake cameraShake;
        [SerializeField] private TrajectoryVisualizer trajectory = new TrajectoryVisualizer();

        [Header("Barrel Motion")] [SerializeField]
        private float recoilDistance = 0.3f;

        [SerializeField] private float recoilSpeed = 10f;
        [SerializeField] private float swayAmplitude = 0.05f;
        [SerializeField] private float swaySpeed = 2f;

        [Header("Fire Settings")] public float fireForceMultiplier = 1f;
        [SerializeField] private float baseProjectileForce = 15f;

        private bool _isControlled = false;
        private PlayerController _player;
        private Vector3 _initialBarrelLocalPos;
        private float _recoilOffset = 0f;
        private float _recoilVelocity = 0f;
        private Vector3 _directionOffset = Vector3.zero;
        private float _projectileSpeed = 1f;

        private void Start()
        {
            trajectory.Initialize(gameObject);
            if (barrelPivot != null)
                _initialBarrelLocalPos = barrelPivot.localPosition;
        }

        private void Update()
        {
            if (!_isControlled) return;

            HandleInput();
            UpdateTrajectory();
            ApplyBarrelMotion();
        }

        public float ProjectileSpeed
        {
            get => _projectileSpeed;
            set => _projectileSpeed = Mathf.Max(0f, value);
        }

        public void OnEnterControl(PlayerController player)
        {
            _isControlled = true;
            _player = player;
        }

        public void OnExitControl()
        {
            _isControlled = false;
            _player = null;
            trajectory.Hide();
        }

        private void HandleInput()
        {
            float h = Input.GetAxis("Mouse X");
            float v = -Input.GetAxis("Mouse Y");

            if (barrelPivot != null)
                barrelPivot.Rotate(v * rotationSpeed * Time.deltaTime, h * rotationSpeed * Time.deltaTime, 0f);

            if (Input.GetButtonDown("Fire1"))
                Fire();
        }

        private void ApplyBarrelMotion()
        {
            if (barrelPivot == null) return;

            float swayOffset = Mathf.Sin(Time.time * swaySpeed) * swayAmplitude;
            _recoilOffset = Mathf.SmoothDamp(_recoilOffset, 0f, ref _recoilVelocity, 0.1f);
            barrelPivot.localPosition = _initialBarrelLocalPos + barrelPivot.forward * (_recoilOffset + swayOffset);
        }

        private void UpdateTrajectory()
        {
            if (firePoint != null)
            {
                Vector3 startPos = firePoint.position;
                Vector3 startVel = GetShootDirection() * baseProjectileForce * fireForceMultiplier;
                if (projectilePrefab != null)
                {
                    int projectileLayer = projectilePrefab.layer;
                    trajectory.ignoreLayerMask |= (1 << projectileLayer);
                }

                trajectory.Show(startPos, startVel);
            }
        }

        private void Fire()
        {
            if (!CanFire()) return;

            ApplyRecoilAndShake();

            Vector3 shootVelocity = GetShootVelocity();

            GameObject projObj = SpawnProjectile(shootVelocity);
            if (projObj != null)
                SetupProjectile(projObj, shootVelocity);
        }

        private bool CanFire()
        {
            return projectilePrefab != null && firePoint != null;
        }

        private void ApplyRecoilAndShake()
        {
            cameraShake.Shake();
            _recoilOffset = -recoilDistance;
        }

        private Vector3 GetShootVelocity()
        {
            return GetShootDirection() * baseProjectileForce * fireForceMultiplier;
        }

        private GameObject SpawnProjectile(Vector3 velocity)
        {
            if (ProjectilePool.Instance != null)
                return ProjectilePool.Instance.CreateProjectile(firePoint.position, velocity);

            return Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        }

        private void SetupProjectile(GameObject projObj, Vector3 velocity)
        {
            var projectileScript = projObj.GetComponent<Projectile>();
            if (projectileScript != null)
            {
                projectileScript.SetDirection(velocity);
                projectileScript.SetSpeedMultiplier(_projectileSpeed);
            }
        }

        private Vector3 GetShootDirection()
        {
            Vector3 direction = firePoint.forward;
            if (_directionOffset != Vector3.zero)
                direction = Quaternion.Euler(_directionOffset) * direction;
            return direction.normalized;
        }

        private void OnDestroy()
        {
            trajectory.Cleanup();
        }
    }
}