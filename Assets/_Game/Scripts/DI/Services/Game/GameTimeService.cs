using System;
using UnityEngine;

namespace Source.Scripts.DI.Services.Game
{
    public interface IGameTimeService
    {
        /// <summary>
        /// first argument time, second fixed delta
        /// </summary>
        public event Action<float, float> Tick;

        public float CurrentLevelTime { get; }

        public float FixedDeltaTime { get; }
    }

    public class GameTimeService : MonoBehaviour, IGameTimeService
    {
        private float _levelTime = 0;

        public event Action<float, float> Tick;

        public float CurrentLevelTime => _levelTime;

        public float FixedDeltaTime => Time.fixedDeltaTime;

        private void FixedUpdate()
        {
            _levelTime += Time.fixedDeltaTime;
            Tick?.Invoke(_levelTime, Time.fixedDeltaTime);
        }
    }
}
