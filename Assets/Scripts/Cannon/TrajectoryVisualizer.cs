using UnityEngine;

namespace Cannon
{
    [System.Serializable]
    public class TrajectoryVisualizer
    {
        [Header("Settings")] [SerializeField] private bool showTrajectory = true;
        [SerializeField] private int trajectoryPoints = 30;
        [SerializeField] private float trajectoryTimeStep = 0.1f;
        [SerializeField] private LayerMask obstacleLayerMask = -1;
        [SerializeField] private Material trajectoryMaterial;

        [Header("Ricochet")] public bool enableRicochet = true;
        public float ricochetDamping = 0.7f;

        public LayerMask ignoreLayerMask = 0;

        private LineRenderer _line;
        private Material _matInstance;
        private Vector3[] _currentPoints;

        public void Initialize(GameObject parent)
        {
            _line = parent.GetComponent<LineRenderer>();
            if (_line == null)
            {
                _line = parent.AddComponent<LineRenderer>();
            }

            _line.startWidth = 0.15f;
            _line.endWidth = 0.15f;
            _line.useWorldSpace = true;
            _line.enabled = false;
            _line.positionCount = 0;

            if (trajectoryMaterial != null)
            {
                _matInstance = new Material(trajectoryMaterial);
                _line.material = _matInstance;
            }
        }

        public void Cleanup()
        {
            if (_matInstance != null)
                Object.DestroyImmediate(_matInstance);
        }

        public void Show(Vector3 startPos, Vector3 startVel)
        {
            if (!showTrajectory || _line == null)
            {
                Hide();
                return;
            }

            var points = CalculateTrajectory(startPos, startVel);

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

        private Vector3[] CalculateTrajectory(Vector3 startPos, Vector3 startVel)
        {
            var points = new System.Collections.Generic.List<Vector3>();
            bool hasRicocheted = false;
            Vector3 pos = startPos;
            Vector3 vel = startVel;

            LayerMask finalMask = obstacleLayerMask & ~ignoreLayerMask;

            for (int i = 0; i < trajectoryPoints; i++)
            {
                points.Add(pos);

                vel = ApplyGravity(vel);
                Vector3 nextPos = GetNextPosition(pos, vel);

                if (CheckCollision(pos, nextPos, finalMask, out RaycastHit hit))
                {
                    points.Add(hit.point);

                    if (TryRicochet(ref vel, hit, ref pos, ref hasRicocheted))
                        continue;

                    break;
                }

                pos = nextPos;

                if (pos.y < -50f) break;
            }

            return points.ToArray();
        }

        private Vector3 ApplyGravity(Vector3 velocity)
        {
            return velocity + Physics.gravity * trajectoryTimeStep;
        }

        private Vector3 GetNextPosition(Vector3 position, Vector3 velocity)
        {
            return position + velocity * trajectoryTimeStep;
        }

        private bool CheckCollision(Vector3 from, Vector3 to, LayerMask mask, out RaycastHit hit)
        {
            return Physics.Linecast(from, to, out hit, mask);
        }

        private bool TryRicochet(ref Vector3 velocity, RaycastHit hit, ref Vector3 position, ref bool hasRicocheted)
        {
            if (!enableRicochet || hasRicocheted || velocity.magnitude <= 2f)
                return false;

            velocity = Vector3.Reflect(velocity, hit.normal) * ricochetDamping;
            position = hit.point + hit.normal * 0.01f;
            hasRicocheted = true;
            return true;
        }

        private bool PointsEqual(Vector3[] a, Vector3[] b)
        {
            if (a == null || b == null) return a == b;
            if (a.Length != b.Length) return false;

            for (int i = 0; i < a.Length; i++)
            {
                if (Vector3.Distance(a[i], b[i]) > 0.01f) return false;
            }

            return true;
        }
    }
}