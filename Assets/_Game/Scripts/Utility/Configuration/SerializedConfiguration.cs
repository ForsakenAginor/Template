using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace Source.Scripts.Utility.Configuration
{
    public abstract class SerializedConfiguration<T1, T2> : ScriptableObject
    {
        [SerializeField, SerializedDictionary] private SerializedDictionary<T1, T2> _data = new();

        protected IReadOnlyDictionary<T1, T2> Data => _data;

        internal void ReplaceData(IReadOnlyDictionary<T1, T2> data)
        {
            if (data == null)
                throw new System.ArgumentNullException(nameof(data));

            if (ReferenceEquals(data, _data))
                return;

            SerializedDictionary<T1, T2> replacement = new();

            foreach (KeyValuePair<T1, T2> pair in data)
                replacement.Add(pair.Key, pair.Value);

            _data = replacement;
        }

        public T2 GetObjectByKey(T1 key)
        {
            if (_data.TryGetValue(key, out T2 value))
                return value;

            throw new KeyNotFoundException($"{ToString()}: Key not found in configuration: {key.ToString()}");
        }
    }
}
