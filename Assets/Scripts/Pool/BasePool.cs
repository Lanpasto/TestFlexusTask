using UnityEngine;
using System.Collections.Generic;
using System.Collections;

namespace Cannon
{
    // Базовий абстрактний клас для всіх пулів
    public abstract class BasePool<T> : MonoBehaviour where T : BasePool<T>
    {
        [Header("Base Pool Settings")] public int poolSize = 20;
        public Transform poolParent;

        protected Queue<GameObject> _pool = new Queue<GameObject>();
        protected HashSet<GameObject> _activeObjects = new HashSet<GameObject>();
        protected GameObject _prefab;

        // Singleton pattern
        public static T Instance { get; protected set; }

        protected virtual void Awake()
        {
            if (Instance == null)
            {
                Instance = (T)this;
                DontDestroyOnLoad(gameObject);
                InitializePool();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        protected virtual void InitializePool()
        {
            if (_prefab == null)
            {
                _prefab = GetPrefab();
                if (_prefab == null)
                {
                    Debug.LogError($"{GetType().Name}: Префаб не встановлений!");
                    return;
                }
            }

            CreatePoolContainer();

            for (int i = 0; i < poolSize; i++)
            {
                GameObject obj = CreatePoolObject();
                obj.SetActive(false);
                _pool.Enqueue(obj);
            }

            Debug.Log($"{GetType().Name}: Створено пул з {poolSize} об'єктів");
        }

        protected virtual void CreatePoolContainer()
        {
            if (poolParent == null)
            {
                GameObject container = new GameObject($"{GetType().Name}_Container");
                container.transform.parent = transform;
                poolParent = container.transform;
            }
        }

        protected virtual GameObject CreatePoolObject()
        {
            return Instantiate(_prefab, poolParent);
        }

        public virtual GameObject GetObject()
        {
            GameObject obj;

            if (_pool.Count > 0)
            {
                obj = _pool.Dequeue();
            }
            else
            {
                obj = CreatePoolObject();
                Debug.Log($"{GetType().Name}: Пул розширено");
            }

            obj.SetActive(true);
            _activeObjects.Add(obj);

            OnObjectTaken(obj);
            return obj;
        }

        public virtual void ReturnObject(GameObject obj)
        {
            if (obj == null || !_activeObjects.Contains(obj))
                return;

            _activeObjects.Remove(obj);
            obj.SetActive(false);

            OnObjectReturned(obj);

            obj.transform.position = Vector3.zero;
            obj.transform.rotation = Quaternion.identity;
            obj.transform.parent = poolParent;

            _pool.Enqueue(obj);
        }

        public virtual void ReturnAllObjects()
        {
            var activeList = new List<GameObject>(_activeObjects);
            foreach (var obj in activeList)
            {
                ReturnObject(obj);
            }
        }

        public void GetPoolStats(out int totalInPool, out int activeCount)
        {
            totalInPool = _pool.Count;
            activeCount = _activeObjects.Count;
        }

        // Абстрактні методи для перевизначення в дочірніх класах
        protected abstract GameObject GetPrefab();

        protected virtual void OnObjectTaken(GameObject obj)
        {
        }

        protected virtual void OnObjectReturned(GameObject obj)
        {
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        // Debug GUI
        protected virtual void OnGUI()
        {
            if (Debug.isDebugBuild)
            {
                int yOffset = GetDebugYOffset();
                GUI.Label(new Rect(10, yOffset, 200, 20),
                    $"{GetType().Name}: Pool:{_pool.Count} Active:{_activeObjects.Count}");
            }
        }

        protected virtual int GetDebugYOffset()
        {
            return 10; // Перевизначити в дочірніх класах для різних позицій
        }
    }
}