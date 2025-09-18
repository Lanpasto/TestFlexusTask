 using System.Collections;
 using System.Collections.Generic;
 using Cannon;
 using UnityEngine;

 public class EffectPool : BasePool<EffectPool>
    {
        [Header("Effect Settings")]
        public GameObject[] effectPrefabs;
        public float defaultEffectDuration = 3f;
        
        private Dictionary<GameObject, Queue<GameObject>> _effectPools = new Dictionary<GameObject, Queue<GameObject>>();
        private Dictionary<GameObject, GameObject> _activePrefabMap = new Dictionary<GameObject, GameObject>();

        protected override GameObject GetPrefab()
        {
            return null; // Не використовуємо один префаб
        }

        protected override void InitializePool()
        {
            if (effectPrefabs == null || effectPrefabs.Length == 0)
            {
                Debug.LogWarning("EffectPool: Немає префабів ефектів!");
                return;
            }

            CreatePoolContainer();

            foreach (var effectPrefab in effectPrefabs)
            {
                if (effectPrefab == null) continue;

                var pool = new Queue<GameObject>();
                
                for (int i = 0; i < poolSize; i++)
                {
                    GameObject effect = Instantiate(effectPrefab, poolParent);
                    effect.SetActive(false);
                    pool.Enqueue(effect);
                }

                _effectPools[effectPrefab] = pool;
            }

            Debug.Log($"EffectPool: Створено {_effectPools.Count} типів ефектів");
        }

        public GameObject PlayEffect(GameObject effectPrefab, Vector3 position, Quaternion rotation = default)
        {
            if (!_effectPools.ContainsKey(effectPrefab))
            {
                Debug.LogWarning($"EffectPool: Ефект {effectPrefab.name} не в пулі!");
                return null;
            }

            GameObject effect;
            var pool = _effectPools[effectPrefab];

            if (pool.Count > 0)
            {
                effect = pool.Dequeue();
            }
            else
            {
                effect = Instantiate(effectPrefab, poolParent);
            }

            effect.transform.position = position;
            effect.transform.rotation = rotation == default ? Quaternion.identity : rotation;
            effect.SetActive(true);
            
            _activeObjects.Add(effect);
            _activePrefabMap[effect] = effectPrefab;

            StartCoroutine(ReturnEffectAfterTime(effect, effectPrefab));
            return effect;
        }

        public GameObject PlayEffect(int effectIndex, Vector3 position, Quaternion rotation = default)
        {
            if (effectPrefabs == null || effectIndex < 0 || effectIndex >= effectPrefabs.Length)
                return null;
            
            return PlayEffect(effectPrefabs[effectIndex], position, rotation);
        }

        private IEnumerator ReturnEffectAfterTime(GameObject effect, GameObject prefab)
        {
            ParticleSystem[] particles = effect.GetComponentsInChildren<ParticleSystem>();
            
            if (particles.Length > 0)
            {
                float maxDuration = 0f;
                foreach (var ps in particles)
                {
                    if (ps.main.loop) continue;
                    
                    float duration = ps.main.duration + ps.main.startLifetime.constantMax;
                    if (duration > maxDuration)
                        maxDuration = duration;
                }
                yield return new WaitForSeconds(maxDuration + 0.5f);
            }
            else
            {
                yield return new WaitForSeconds(defaultEffectDuration);
            }

            ReturnEffect(effect, prefab);
        }

        public void ReturnEffect(GameObject effect, GameObject prefab)
        {
            if (effect == null || !_activeObjects.Contains(effect))
                return;

            _activeObjects.Remove(effect);
            _activePrefabMap.Remove(effect);
            effect.SetActive(false);

            // Скидаємо Particle Systems
            ParticleSystem[] particles = effect.GetComponentsInChildren<ParticleSystem>();
            foreach (var ps in particles)
            {
                ps.Clear();
                ps.Stop();
            }

            if (_effectPools.ContainsKey(prefab))
            {
                _effectPools[prefab].Enqueue(effect);
            }
        }

        protected override int GetDebugYOffset()
        {
            return 30;
        }

        protected override void OnGUI()
        {
            if (Debug.isDebugBuild)
            {
                int yOffset = 30;
                foreach (var kvp in _effectPools)
                {
                    string effectName = kvp.Key.name;
                    int poolCount = kvp.Value.Count;
                    GUI.Label(new Rect(10, yOffset, 250, 20), $"Effect {effectName}: {poolCount}");
                    yOffset += 20;
                }
                GUI.Label(new Rect(10, yOffset, 200, 20), $"Active Effects: {_activeObjects.Count}");
            }
        }
    }
