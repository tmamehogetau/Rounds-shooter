using Rounds2.Config;
using UnityEngine;

namespace Rounds2.Combat
{
    public static class WeaponSpawnPoint
    {
        public static Vector2 FromShooter(Vector2 shooterPosition, Vector2 aimDirection)
        {
            return FromShooter(shooterPosition, aimDirection, bodyScale: 1f);
        }

        public static Vector2 FromShooter(Vector2 shooterPosition, Vector2 aimDirection, float bodyScale)
        {
            Vector2 direction = aimDirection.sqrMagnitude > 0.001f ? aimDirection.normalized : Vector2.right;
            return shooterPosition + direction * CombatTuning.BulletSpawnForwardOffset * Mathf.Max(0.1f, bodyScale);
        }

        public static Vector2 ResolveRequestedSpawn(Vector2 serverSpawn, Vector2 requestedSpawn, Vector2 aimDirection)
        {
            float maxDistance = CombatTuning.FireSpawnPredictionTolerance;
            if (Vector2.Distance(serverSpawn, requestedSpawn) > maxDistance)
            {
                return serverSpawn;
            }

            return requestedSpawn;
        }
    }
}
