using UnityEngine;

namespace Cannon
{
    public class CannonSetup : MonoBehaviour
    {
        [Header("Cannon Settings")]
        public Transform barrelPivot;
        public float rotationSpeed = 30f;
        public GameObject projectilePrefab;
        public Transform firePoint;
        public float projectileSpeed = 20f;
        
        [Header("Direction Fix")]
        public bool reverseDirection = false;
        public Vector3 directionOffset = Vector3.zero;

        [Header("Trajectory")]
        public TrajectoryVisualizer trajectory = new TrajectoryVisualizer();
        
        private bool _isControlled = false;  // ВИПРАВЛЕНО: замінив * на _
        private PlayerController _player;  // ВИПРАВЛЕНО: замінив * на _

        void Start()
        {
            trajectory.Initialize(gameObject);
        }

        void Update()
        {
            if (!_isControlled) return;

            HandleInput();
            UpdateTrajectory();
        }

        void HandleInput()
        {
            float h = Input.GetAxis("Mouse X");
            float v = -Input.GetAxis("Mouse Y");

            if (barrelPivot != null)
                barrelPivot.Rotate(v * rotationSpeed * Time.deltaTime,
                    h * rotationSpeed * Time.deltaTime, 0f);

            if (Input.GetButtonDown("Fire1"))
                Fire();
        }

        void UpdateTrajectory()
        {
            if (firePoint != null)
            {
                Vector3 startPos = firePoint.position;
                Vector3 startVel = GetShootDirection() * projectileSpeed;
                
                // Автоматично ігноруємо снаряди під час розрахунку траєкторії
                if (projectilePrefab != null)
                {
                    int projectileLayer = projectilePrefab.layer;
                    trajectory.ignoreLayerMask |= (1 << projectileLayer);
                }
                
                trajectory.Show(startPos, startVel);
            }
        }

        public void OnEnterControl(PlayerController player)
        {
            _isControlled = true;  // ВИПРАВЛЕНО: замінив isControlled на _isControlled
            _player = player;  // ВИПРАВЛЕНО: замінив player на _player
        }

        public void OnExitControl()
        {
            _isControlled = false;
            _player = null;
            trajectory.Hide();
        }

        void Fire()
        {
            if (projectilePrefab == null || firePoint == null) return;

            // ПОКРАЩЕНО: Використовуємо новий метод пулу
            if (ProjectilePool.Instance != null)
            {
                ProjectilePool.Instance.CreateProjectile(firePoint.position, GetShootDirection());
            }
            else
            {
                // Fallback
                GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
                var projectileScript = proj.GetComponent<Projectile>();
                if (projectileScript != null)
                    projectileScript.SetDirection(GetShootDirection());
            }
        }

        void ShowTrajectory()
        {
            if (_isControlled)
                UpdateTrajectory();
        }

        Vector3 GetShootDirection()
        {
            Vector3 direction = firePoint.forward;
            
            if (reverseDirection)
                direction = -direction;
                
            if (directionOffset != Vector3.zero)
                direction = Quaternion.Euler(directionOffset) * direction;
            
            return direction.normalized;
        }

        void OnDestroy()
        {
            trajectory.Cleanup();
        }
    }
}