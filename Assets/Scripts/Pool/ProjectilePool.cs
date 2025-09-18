using UnityEngine;

namespace Cannon
{
    public class ProjectilePool : BasePool<ProjectilePool>
    {
        [Header("Projectile Settings")]
        [SerializeField] private GameObject projectilePrefab;

        protected override GameObject GetPrefab()
        {
            return projectilePrefab;
        }

        protected override void OnObjectTaken(GameObject obj)
        {
            var projectileScript = obj.GetComponent<Projectile>();
            if (projectileScript != null)
                projectileScript.ResetProjectile();
        }

        protected override int GetDebugYOffset()
        {
            return 10;
        }

        public GameObject CreateProjectile(Vector3 position, Vector3 direction)
        {
            GameObject projectile = GetObject();
            projectile.transform.position = position;

            var script = projectile.GetComponent<Projectile>();
            if (script != null)
                script.SetDirection(direction);

            return projectile;
        }

        public GameObject GetProjectile()
        {
            return GetObject();
        }

        public void ReturnProjectile(GameObject projectile)
        {
            ReturnObject(projectile);
        }

        public void ReturnAllProjectiles()
        {
            ReturnAllObjects();
        }
    }
}