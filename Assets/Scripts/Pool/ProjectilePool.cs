using UnityEngine;
using System.Collections.Generic;

namespace Cannon
{
    public class ProjectilePool : BasePool<ProjectilePool>
    {
        [Header("Projectile Settings")]
        public GameObject projectilePrefab;

        protected override GameObject GetPrefab()
        {
            return projectilePrefab;
        }

        protected override void OnObjectTaken(GameObject obj)
        {
            var projectileScript = obj.GetComponent<Projectile>();
            if (projectileScript != null)
            {
                projectileScript.ResetProjectile();
            }
        }

        protected override int GetDebugYOffset()
        {
            return 10;
        }

        // Публічний метод для створення снаряда в певній позиції
        public GameObject CreateProjectile(Vector3 position, Vector3 direction)
        {
            GameObject projectile = GetObject();
            projectile.transform.position = position;
            
            var script = projectile.GetComponent<Projectile>();
            if (script != null)
            {
                script.SetDirection(direction);
            }
            
            return projectile;
        }

        // DEPRECATED: Залишено для зворотної сумісності
        public GameObject GetProjectile()
        {
            return GetObject();
        }

        // DEPRECATED: Залишено для зворотної сумісності  
        public void ReturnProjectile(GameObject projectile)
        {
            ReturnObject(projectile);
        }

        // DEPRECATED: Залишено для зворотної сумісності
        public void ReturnAllProjectiles()
        {
            ReturnAllObjects();
        }
    }
}