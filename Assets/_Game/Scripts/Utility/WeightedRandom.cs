using System;
using System.Collections.Generic;

namespace Source.Scripts.Utility
{
    public static class WeightedRandom
    {
        public static int GetIndex(IReadOnlyList<int> weights)
        {
            if (weights == null)
                throw new ArgumentNullException(nameof(weights));

            long totalWeight = 0;

            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i] < 0)
                    throw new ArgumentOutOfRangeException(nameof(weights), "Weights cannot be negative.");

                totalWeight += weights[i];
            }

            if (totalWeight <= 0)
                throw new ArgumentException("The total weight must be greater than zero.", nameof(weights));

            double randomValue = UnityEngine.Random.value * totalWeight;
            long cumulativeWeight = 0;

            for (int i = 0; i < weights.Count; i++)
            {
                cumulativeWeight += weights[i];

                if (randomValue < cumulativeWeight)
                    return i;
            }

            return weights.Count - 1;
        }

        public static int GetIndex(IReadOnlyList<float> weights)
        {
            if (weights == null)
                throw new ArgumentNullException(nameof(weights));

            float totalWeight = 0f;
            int lastPositiveIndex = -1;

            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i] < 0f)
                    throw new ArgumentOutOfRangeException(nameof(weights), "Weights cannot be negative.");

                if (weights[i] > 0f)
                    lastPositiveIndex = i;

                totalWeight += weights[i];
            }

            if (totalWeight <= 0f)
                throw new ArgumentException("The total weight must be greater than zero.", nameof(weights));

            float randomValue = UnityEngine.Random.Range(0f, totalWeight);
            float cumulativeWeight = 0f;

            for (int i = 0; i < weights.Count; i++)
            {
                cumulativeWeight += weights[i];

                if (randomValue < cumulativeWeight)
                    return i;
            }

            return lastPositiveIndex;
        }
    }
}