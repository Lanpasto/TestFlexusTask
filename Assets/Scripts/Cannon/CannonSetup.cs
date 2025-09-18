using UnityEngine;

namespace Cannon
{
    public class CannonSetup : MonoBehaviour
    {
        [Header("Cannon Settings")]
        public Transform barrelPivot;
        public float rotationSpeed = 60f;
        public GameObject projectilePrefab;
        public Transform firePoint;
        
        [Header("Direction Control")]
        [Tooltip("Напрямок пострілу відносно barrelPivot. За замовчуванням вперед.")]
        public Vector3 shootDirection = Vector3.forward;
        
        [Header("Pitch/Yaw Limits")]
        public float maxPitch = 75f;
        public float minPitch = -5f;
        public float maxYaw = 90f;
        public float minYaw = -90f;

        bool _isControlled = false;
        PlayerController _player;

        float _yaw;
        float _pitch;

        void Update()
        {
            if (!_isControlled) return;

            HandleLook();

            if (Input.GetButtonDown("Fire1"))
                Fire();
        }

        void HandleLook()
        {
            float h = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            float v = Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;

            _yaw += h;
            _pitch -= v; // Можете спробувати _pitch += v якщо хочете інвертувати вертикальну вісь
            
            // Обмеження кутів
            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);
            _yaw = Mathf.Clamp(_yaw, minYaw, maxYaw);

            if (barrelPivot != null)
                barrelPivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        public void OnEnterControl(PlayerController player)
        {
            _isControlled = true;
            _player = player;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void OnExitControl()
        {
            _isControlled = false;
            _player = null;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Fire()
        {
            if (projectilePrefab == null || firePoint == null)
                return;

            // Обчислюємо напрямок стрільби незалежно від орієнтації моделі
            Vector3 worldShootDir = GetShootDirection();

            GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(worldShootDir));

            var projectileScript = proj.GetComponent<Projectile>();
            if (projectileScript != null)
                projectileScript.SetDirection(worldShootDir);
                
            // Дебаг візуалізація
            Debug.DrawRay(firePoint.position, worldShootDir * 10f, Color.cyan, 2f);
            Debug.Log($"Pitch: {_pitch:F1}°, Yaw: {_yaw:F1}° -> Direction: {worldShootDir}");
        }

        /// <summary>
        /// Обчислює напрямок стрільби у світових координатах
        /// </summary>
        Vector3 GetShootDirection()
        {
            // Створюємо напрямок стрільби безпосередньо з кутів, а не через Transform
            // Це гарантує стабільний напрямок незалежно від орієнтації моделі
            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 localDirection = rotation * shootDirection.normalized;
            
            // Перетворюємо в світові координати відносно основи пушки
            if (barrelPivot != null)
            {
                return barrelPivot.parent.TransformDirection(localDirection);
            }
            else
            {
                return transform.TransformDirection(localDirection);
            }
        }

        /// <summary>
        /// Скидає кути пушки до початкового стану
        /// </summary>
        public void ResetAngles()
        {
            _yaw = 0f;
            _pitch = 0f;
            if (barrelPivot != null)
                barrelPivot.localRotation = Quaternion.identity;
        }

        /// <summary>
        /// Встановлює конкретні кути пушки
        /// </summary>
        public void SetAngles(float pitch, float yaw)
        {
            _pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            _yaw = Mathf.Clamp(yaw, minYaw, maxYaw);
            
            if (barrelPivot != null)
                barrelPivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        void OnDrawGizmosSelected()
        {
            if (firePoint != null)
            {
                Vector3 worldShootDir = GetShootDirection();
                
                // Основний напрямок стрільби (зелений)
                Gizmos.color = Color.green;
                Gizmos.DrawRay(firePoint.position, worldShootDir * 5f);
                
                // Позначаємо точку пострілу
                Gizmos.color = Color.white;
                Gizmos.DrawWireSphere(firePoint.position, 0.1f);
                
                // Показуємо локальний напрямок (синій)
                if (barrelPivot != null)
                {
                    Gizmos.color = Color.blue;
                    Vector3 localDir = barrelPivot.TransformDirection(shootDirection);
                    Gizmos.DrawRay(firePoint.position, localDir * 3f);
                }
                
                // Діапазон кутів (жовтий)
                if (barrelPivot != null)
                {
                    Gizmos.color = Color.yellow;
                    Vector3 center = barrelPivot.position;
                    
                    // Показуємо мінімальний та максимальний кути підйому
                    Vector3 minPitchDir = Quaternion.Euler(minPitch, _yaw, 0) * shootDirection;
                    Vector3 maxPitchDir = Quaternion.Euler(maxPitch, _yaw, 0) * shootDirection;
                    
                    Gizmos.DrawRay(center, barrelPivot.TransformDirection(minPitchDir) * 2f);
                    Gizmos.DrawRay(center, barrelPivot.TransformDirection(maxPitchDir) * 2f);
                }
            }
        }

        void OnValidate()
        {
            // Автоматично нормалізуємо напрямок стрільби в редакторі
            if (shootDirection != Vector3.zero)
                shootDirection = shootDirection.normalized;
        }
    }
}