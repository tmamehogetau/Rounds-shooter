using Rounds2.Config;

namespace Rounds2.Cards
{
    public readonly struct CombatCardStats
    {
        public CombatCardStats(int magazineSize, float reloadSeconds, float shieldActiveSeconds, float shieldCooldownSeconds)
            : this(
                magazineSize,
                reloadSeconds,
                shieldActiveSeconds,
                shieldCooldownSeconds,
                ShotProfile.Base,
                projectileBounces: 0,
                maxHealth: CombatTuning.BaseHealth,
                bodyScale: 0.5f,
                lifeStealPercent: 0f)
        {
        }

        public CombatCardStats(
            int magazineSize,
            float reloadSeconds,
            float shieldActiveSeconds,
            float shieldCooldownSeconds,
            ShotProfile shotProfile,
            int projectileBounces,
            int maxHealth,
            float bodyScale,
            float lifeStealPercent)
        {
            MagazineSize = magazineSize;
            ReloadSeconds = reloadSeconds;
            ShieldActiveSeconds = shieldActiveSeconds;
            ShieldCooldownSeconds = shieldCooldownSeconds;
            ShotProfile = shotProfile;
            ProjectileBounces = projectileBounces;
            MaxHealth = maxHealth;
            BodyScale = bodyScale;
            LifeStealPercent = lifeStealPercent;
        }

        public int MagazineSize { get; }
        public float ReloadSeconds { get; }
        public float ShieldActiveSeconds { get; }
        public float ShieldCooldownSeconds { get; }
        public ShotProfile ShotProfile { get; }
        public int ProjectileBounces { get; }
        public int MaxHealth { get; }
        public float BodyScale { get; }
        public float LifeStealPercent { get; }

        public static CombatCardStats Base => new(
            CombatTuning.MagazineSize,
            CombatTuning.ReloadSeconds,
            CombatTuning.ShieldActiveSeconds,
            CombatTuning.ShieldCooldownSeconds,
            ShotProfile.Base,
            projectileBounces: 0,
            maxHealth: CombatTuning.BaseHealth,
            bodyScale: 0.5f,
            lifeStealPercent: 0f);
    }
}
