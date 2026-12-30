using System;
using Source.Scripts.Utility.Pools;
using UnityEngine;

namespace Source.Scripts.DI.Services.Game
{
    public interface IPoolFactory
    {
        public Pool<T> CreatePool<T>(T prefab, bool collectionCheck = true, int defaultCapacity = 10,
            int maxSize = 10000, string holderName = null, Transform parent = null)
            where T : Poolable;

        public Pool<T> CreatePool<T>(T[] prefabs, bool collectionCheck = true, int defaultCapacity = 10,
            int maxSize = 10000, string holderName = null, Transform parent = null)
            where T : Poolable;
    }

    public class PoolFactory : IPoolFactory
    {
        private readonly IPoolableFactory _poolableFactory;
        private readonly Transform _parent;

        public PoolFactory(IPoolableFactory poolableFactory, Transform parent)
        {
            _poolableFactory = poolableFactory != null ? poolableFactory : throw new ArgumentNullException(nameof(poolableFactory));
            _parent = parent != null ? parent : throw new ArgumentNullException(nameof(parent));
        }

        public Pool<T> CreatePool<T>(T prefab, bool collectionCheck = true, int defaultCapacity = 10,
            int maxSize = 10000, string holderName = null, Transform parent = null)
            where T : Poolable
        {
            if (prefab == null)
                throw new ArgumentNullException(nameof(prefab));

            Transform holder = CreateHolder<T>(holderName, parent);

            return new Pool<T>(
                _poolableFactory,
                prefab,
                holder,
                collectionCheck,
                defaultCapacity,
                maxSize
            );
        }

        public Pool<T> CreatePool<T>(T[] prefabs, bool collectionCheck = true, int defaultCapacity = 10,
            int maxSize = 10000, string holderName = null, Transform parent = null)
            where T : Poolable
        {
            if (prefabs == null || prefabs.Length == 0)
                throw new ArgumentNullException(nameof(prefabs));

            Transform holder = CreateHolder<T>(holderName, parent);

            return new Pool<T>(
                _poolableFactory,
                prefabs,
                holder,
                collectionCheck,
                defaultCapacity,
                maxSize
            );
        }

        private Transform CreateHolder<T>(string holderName, Transform parent) where T : Poolable
        {
            string resolvedHolderName = string.IsNullOrEmpty(holderName) ? $"{typeof(T).Name}Pool" : holderName;
            Transform resolvedParent = parent != null ? parent : _parent;

            if (resolvedParent is RectTransform rectParent)
            {
                GameObject holderObject = new GameObject(resolvedHolderName, typeof(RectTransform));
                RectTransform holder = (RectTransform)holderObject.transform;
                holder.SetParent(rectParent, false);
                holder.anchorMin = Vector2.zero;
                holder.anchorMax = Vector2.one;
                holder.anchoredPosition = Vector2.zero;
                holder.sizeDelta = Vector2.zero;
                return holder;
            }

            GameObject worldHolderObject = new GameObject(resolvedHolderName);
            worldHolderObject.transform.SetParent(resolvedParent);
            return worldHolderObject.transform;
        }
    }
}
