namespace Rounds2.Cards
{
    public readonly struct CardDefinition
    {
        public CardDefinition(
            CardId id,
            string name,
            string effect,
            CardCategory category,
            CardStacking stacking,
            int burstCountDelta = 0,
            int projectileCountDelta = 0,
            int magazineSizeDelta = 0,
            float spreadAngleDegreesDelta = 0f,
            float reloadMultiplier = 1f,
            float reloadSecondsDelta = 0f,
            float shieldActiveSecondsDelta = 0f,
            float shieldCooldownMultiplier = 1f,
            float shieldCooldownSecondsDelta = 0f,
            float projectileSpeedMultiplier = 1f,
            float projectileDamageMultiplier = 1f,
            float projectileScaleMultiplier = 1f,
            int projectileBounces = 0,
            int maxHealthDelta = 0,
            float maxHealthMultiplier = 1f,
            float lifeStealPercentDelta = 0f)
        {
            Id = id;
            Name = name;
            Effect = effect;
            Category = category;
            Stacking = stacking;
            BurstCountDelta = burstCountDelta;
            ProjectileCountDelta = projectileCountDelta;
            MagazineSizeDelta = magazineSizeDelta;
            SpreadAngleDegreesDelta = spreadAngleDegreesDelta;
            ReloadMultiplier = reloadMultiplier;
            ReloadSecondsDelta = reloadSecondsDelta;
            ShieldActiveSecondsDelta = shieldActiveSecondsDelta;
            ShieldCooldownMultiplier = shieldCooldownMultiplier;
            ShieldCooldownSecondsDelta = shieldCooldownSecondsDelta;
            ProjectileSpeedMultiplier = projectileSpeedMultiplier;
            ProjectileDamageMultiplier = projectileDamageMultiplier;
            ProjectileScaleMultiplier = projectileScaleMultiplier;
            ProjectileBounces = projectileBounces;
            MaxHealthDelta = maxHealthDelta;
            MaxHealthMultiplier = maxHealthMultiplier;
            LifeStealPercentDelta = lifeStealPercentDelta;
        }

        public CardId Id { get; }
        public string Name { get; }
        public string Effect { get; }
        public CardCategory Category { get; }
        public CardStacking Stacking { get; }
        public int BurstCountDelta { get; }
        public int ProjectileCountDelta { get; }
        public int MagazineSizeDelta { get; }
        public float SpreadAngleDegreesDelta { get; }
        public float ReloadMultiplier { get; }
        public float ReloadSecondsDelta { get; }
        public float ShieldActiveSecondsDelta { get; }
        public float ShieldCooldownMultiplier { get; }
        public float ShieldCooldownSecondsDelta { get; }
        public float ProjectileSpeedMultiplier { get; }
        public float ProjectileDamageMultiplier { get; }
        public float ProjectileScaleMultiplier { get; }
        public int ProjectileBounces { get; }
        public int MaxHealthDelta { get; }
        public float MaxHealthMultiplier { get; }
        public float LifeStealPercentDelta { get; }
    }
}
