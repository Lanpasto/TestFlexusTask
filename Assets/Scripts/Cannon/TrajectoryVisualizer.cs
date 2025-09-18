using UnityEngine;

namespace Cannon
{
    [System.Serializable]
    public class TrajectoryVisualizer
    {
        [Header("Settings")]
        public bool showTrajectory = true;
        public int trajectoryPoints = 30;
        public float trajectoryTimeStep = 0.1f;
        public LayerMask obstacleLayerMask = -1;
        public Material trajectoryMaterial;
        
        [Header("Bounce")]
        public bool enableBounce = true;
        public int maxBounces = 2;
        public float bounceDamping = 0.6f;
        
        private LineRenderer _line;
        private Material _matInstance;
        private Vector3[] _currentPoints;

        public void Initialize(GameObject parent)
        {
            // Правильно перевіряємо і додаємо LineRenderer
            _line = parent.GetComponent<LineRenderer>();
            if (_line == null)
            {
                _line = parent.AddComponent<LineRenderer>();
            }
            
            // Налаштовуємо LineRenderer
            _line.startWidth = 0.15f;
            _line.endWidth = 0.15f;
            _line.useWorldSpace = true;
            _line.enabled = false;
            _line.positionCount = 0;
            
            // Встановлюємо матеріал
            if (trajectoryMaterial != null)
            {
                _matInstance = new Material(trajectoryMaterial);
                _line.material = _matInstance;
            }
        }

        public void Show(Vector3 startPos, Vector3 startVel)
        {
            if (!showTrajectory || _line == null) 
            {
                Hide();
                return;
            }

            var points = CalculateTrajectory(startPos, startVel);
            
            // Оптимізація: оновлюємо тільки якщо траєкторія змінилась
            if (!PointsEqual(_currentPoints, points))
            {
                _currentPoints = points;
                _line.positionCount = points.Length;
                _line.SetPositions(points);
                _line.enabled = true;
            }
        }

        public void Hide()
        {
            if (_line != null)
                _line.enabled = false;
        }

        Vector3[] CalculateTrajectory(Vector3 pos, Vector3 vel)
        {
            var points = new System.Collections.Generic.List<Vector3>();
            int bounces = 0;
            
            for (int i = 0; i < trajectoryPoints; i++)
            {
                points.Add(pos);
                
                vel += Physics.gravity * trajectoryTimeStep;
                Vector3 nextPos = pos + vel * trajectoryTimeStep;

                if (Physics.Linecast(pos, nextPos, out RaycastHit hit, obstacleLayerMask))
                {
                    points.Add(hit.point);
                    
                    if (enableBounce && bounces < maxBounces && vel.magnitude > 1f)
                    {
                        vel = Vector3.Reflect(vel, hit.normal) * bounceDamping;
                        pos = hit.point + hit.normal * 0.01f;
                        bounces++;
                        continue;
                    }
                    break;
                }
                
                pos = nextPos;
                
                if (pos.y < -50f) break; // Не рахуємо занадто низько
            }

            return points.ToArray();
        }

        bool PointsEqual(Vector3[] a, Vector3[] b)
        {
            if (a == null || b == null) return a == b;
            if (a.Length != b.Length) return false;
            
            for (int i = 0; i < a.Length; i++)
            {
                if (Vector3.Distance(a[i], b[i]) > 0.01f) return false;
            }
            return true;
        }

        public void Cleanup()
        {
            if (_matInstance != null)
                Object.DestroyImmediate(_matInstance);
        }
    }
}