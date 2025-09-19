using System.Collections.Generic;
using UnityEngine;

namespace Pool
{
    public abstract class BasePool<T> : MonoBehaviour where T : BasePool<T>
    {
        [Header("Base Pool Settings")] public int poolSize = 20;
        [SerializeField] protected Transform poolParent;

        protected Queue<GameObject> _pool = new Queue<GameObject>();
        protected HashSet<GameObject> _activeObjects = new HashSet<GameObject>();
        protected GameObject _prefab;

        public static T Instance { get; protected set; }

        public void ReturnObject(GameObject obj)
        {
            if (obj == null || !_activeObjects.Contains(obj))
                return;

            _activeObjects.Remove(obj);
            obj.SetActive(false);

            obj.transform.position = Vector3.zero;
            obj.transform.rotation = Quaternion.identity;
            obj.transform.parent = poolParent;

            _pool.Enqueue(obj);
        }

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
            _prefab = GetPrefab();
            if (_prefab == null)
            {
                return;
            }
            
            CreatePoolContainer();

            for (int i = 0; i < poolSize; i++)
            {
                GameObject obj = CreatePoolObject();
                obj.SetActive(false);
                _pool.Enqueue(obj);
            }
        }

        protected void CreatePoolContainer()
        {
            if (poolParent == null)
            {
                GameObject container = new GameObject($"{GetType().Name}_Container");
                container.transform.parent = transform;
                poolParent = container.transform;
            }
        }

        protected GameObject GetObject()
        {
            GameObject obj = _pool.Count > 0 ? _pool.Dequeue() : CreatePoolObject();

            obj.SetActive(true);
            _activeObjects.Add(obj);

            OnObjectTaken(obj);

            return obj;
        }

        private GameObject CreatePoolObject()
        {
            return Instantiate(_prefab, poolParent);
        }
        
        protected abstract GameObject GetPrefab();

        protected virtual void OnObjectTaken(GameObject obj)
        {
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}