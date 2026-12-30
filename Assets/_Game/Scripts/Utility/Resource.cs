using System;
using R3;

namespace Source.Scripts.Utility
{
    public abstract class Resource : IResource
    {
        private readonly int _maximum;
        private readonly ReactiveProperty<int> _amount;

        public Resource(int amount) : this(amount, amount)
        {
        }

        public Resource(int amount, int maximum = int.MaxValue)
        {
            _amount = amount >= 0 ? new(amount) : throw new ArgumentOutOfRangeException(nameof(amount));
            _maximum = maximum >= amount ? maximum : throw new ArgumentOutOfRangeException(nameof(maximum));
        }

        public Observable<int> ResourceAmount => _amount;

        public int Maximum => _maximum;

        public int Current => _amount.Value;

        public void Set(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            _amount.Value = Math.Min(amount, _maximum);

            if (_amount.Value == 0)
            {
                DoOnResourceOver();
            }
        }

        public void Add(int amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            _amount.Value += Math.Min(amount, _maximum - _amount.Value);
        }

        public bool TrySpent(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            if (_amount.Value < amount)
                return false;

            _amount.Value -= amount;

            if (amount > 0)
                OnAmountSpent();

            return true;
        }

        public void Spent(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            int spent = Math.Min(_amount.Value, amount);
            _amount.Value -= spent;

            if (_amount.Value == 0)
            {
                DoOnResourceOver();
            }

            if (spent > 0)
                OnAmountSpent();
        }

        protected void CallResourceOver()
        {
            _amount.OnCompleted();
        }

        protected virtual void OnAmountSpent()
        {
        }

        protected abstract void DoOnResourceOver();
    }
}
