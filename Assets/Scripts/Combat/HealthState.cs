using System;

namespace Rounds2.Combat
{
    public sealed class HealthState
    {
        public int Current { get; private set; }
        public int MaxHealth { get; private set; }
        public bool IsDead => Current <= 0;

        public bool Reset(int baseHealth)
        {
            MaxHealth = Math.Max(0, baseHealth);
            Current = MaxHealth;
            return IsDead;
        }

        public bool ApplyDamage(int amount)
        {
            if (amount <= 0 || IsDead)
            {
                return false;
            }

            Current = Math.Max(0, Current - amount);
            return IsDead;
        }

        public int Heal(int amount)
        {
            if (amount <= 0 || IsDead)
            {
                return 0;
            }

            int previous = Current;
            Current = Math.Min(MaxHealth, Current + amount);
            return Current - previous;
        }
    }
}
