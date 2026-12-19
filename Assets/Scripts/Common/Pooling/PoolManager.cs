using System;
using System.Collections.Generic;
using UnityEngine;

namespace Common.Pooling
{
    /// <summary>场景级对象池。缓存对象挂在禁用的容器下，租出后由调用方管理状态。</summary>
    public sealed class PoolManager : MonoBehaviour
    {
        private sealed class Pool
        {
            internal GameObject Prefab;
            internal Transform Root;
            internal readonly Stack<GameObject> Available = new();
            internal readonly HashSet<GameObject> Rented = new();
        }

        private readonly Dictionary<string, Pool> _pools = new();

        /// <summary>按名称注册 Prefab，可选择提前创建实例。</summary>
        public void Create(string typeName, GameObject prefab, int preload = 0)
        {
            if (!prefab) throw new ArgumentNullException(nameof(prefab));
            if (preload < 0) throw new ArgumentOutOfRangeException(nameof(preload));
            var pool = new Pool { Prefab = prefab };
            _pools.Add(typeName, pool);
            pool.Root = new GameObject(typeName).transform;
            pool.Root.SetParent(transform, false);
            pool.Root.gameObject.SetActive(false);
            for (int i = 0; i < preload; i++) pool.Available.Push(CreateInactive(pool));
        }

        /// <summary>预热时避免触发 OnEnable。</summary>
        private static GameObject CreateInactive(Pool pool)
        {
            var instance = Instantiate(pool.Prefab, pool.Root, false);
            instance.SetActive(false);
            return instance;
        }

        /// <summary>在目标父节点下激活实例，保留 Prefab 的本地变换。</summary>
        public GameObject Get(string typeName, Transform parent = null)
        {
            var pool = _pools[typeName];
            var obj = pool.Available.Count == 0 ? CreateInactive(pool) : pool.Available.Pop();
            pool.Rented.Add(obj);
            obj.transform.SetParent(parent, false);
            var source = pool.Prefab.transform;
            obj.transform.SetLocalPositionAndRotation(source.localPosition, source.localRotation);
            obj.transform.localScale = source.localScale;
            obj.SetActive(true);
            return obj;
        }

        /// <summary>租用带指定组件的对象。</summary>
        public T Get<T>(string typeName, Transform parent = null) where T : Component
        {
            if (!_pools[typeName].Prefab.GetComponent<T>()) throw new MissingComponentException(typeof(T).Name);
            return Get(typeName, parent).GetComponent<T>();
        }

        /// <summary>只接受本池借出的实例，重复回收直接报错。</summary>
        public void Recycle(string typeName, GameObject go)
        {
            var pool = _pools[typeName];
            if (!pool.Rented.Remove(go)) throw new InvalidOperationException($"对象未从 {typeName} 借出。");
            go.SetActive(false);
            go.transform.SetParent(pool.Root, false);
            pool.Available.Push(go);
        }

        /// <summary>检查当前是否有可复用的实例。</summary>
        public bool HasCache(string typeName) => _pools[typeName].Available.Count != 0;

        /// <summary>所有实例归还后释放指定池。</summary>
        public void RemoveObjectPoolByName(string key)
        {
            var pool = _pools[key];
            if (pool.Rented.Count != 0) throw new InvalidOperationException($"{key} 仍有未归还的实例。");
            _pools.Remove(key);
            Destroy(pool.Root.gameObject);
        }
    }
}
