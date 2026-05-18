using FishNet.Object;
using Rounds2.Cards;
using Rounds2.Config;
using System;
using UnityEngine;

namespace Rounds2.Combat
{
    public sealed class Health : NetworkBehaviour
    {
        private HealthState state = new();
        private HealthVisuals visuals;
        private PlayerCardLoadout loadout;

        public event Action<Health> Changed;
        public event Action<Health> Died;

        public int Current => state.Current;
        public int MaxHealth => state.MaxHealth;
        public bool IsDead => state.IsDead;

        private void Awake()
        {
            EnsureState();
            visuals = GetComponent<HealthVisuals>();
            loadout = GetComponent<PlayerCardLoadout>();
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            ResetHealthCore();
        }

        [Server]
        public void ResetHealth()
        {
            ResetHealthCore();
        }

        internal void ResetHealthCore(bool syncObservers = true)
        {
            EnsureState();
            loadout ??= GetComponent<PlayerCardLoadout>();
            CombatCardStats stats = loadout != null ? loadout.Stats : CombatCardStats.Base;
            state.Reset(stats.MaxHealth);
            SetBodyScale(stats.BodyScale);
            SetAliveVisualState(true);
            Changed?.Invoke(this);

            if (syncObservers && UnityEngine.Application.isPlaying && IsSpawned)
            {
                SetAliveVisualStateObserversRpc(true);
                SetBodyScaleObserversRpc(stats.BodyScale);
            }
        }

        [Server]
        public int ApplyDamage(int amount)
        {
            EnsureState();
            if (amount <= 0 || IsDead)
            {
                return 0;
            }

            int previous = state.Current;
            if (state.ApplyDamage(amount))
            {
                Changed?.Invoke(this);

                if (UnityEngine.Application.isPlaying && IsSpawned)
                {
                    SetAliveVisualStateObserversRpc(false);
                }
                else
                {
                    SetAliveVisualState(false);
                }

                UnityEngine.Debug.Log($"Rounds2 {name} took {amount} damage and died at {FormatPosition(transform.position)}.");
                Died?.Invoke(this);
                return previous;
            }

            Changed?.Invoke(this);
            PlayDamageFeedback();
            UnityEngine.Debug.Log($"Rounds2 {name} took {amount} damage. HP: {Current}. pos={FormatPosition(transform.position)}");
            return previous - state.Current;
        }

        [Server]
        public int Heal(int amount)
        {
            EnsureState();
            int healed = state.Heal(amount);
            if (healed <= 0)
            {
                return 0;
            }

            Changed?.Invoke(this);
            UnityEngine.Debug.Log($"Rounds2 {name} healed {healed}. HP: {Current}. pos={FormatPosition(transform.position)}");
            return healed;
        }

        private void PlayDamageFeedback()
        {
            if (visuals == null)
            {
                visuals = GetComponent<HealthVisuals>();
            }

            if (UnityEngine.Application.isPlaying && IsSpawned)
            {
                PlayDamageFeedbackObserversRpc();
                return;
            }

            visuals?.PlayDamageFeedback();
        }

        [ObserversRpc(RunLocally = true)]
        private void PlayDamageFeedbackObserversRpc()
        {
            if (visuals == null)
            {
                visuals = GetComponent<HealthVisuals>();
            }

            visuals?.PlayDamageFeedback();
        }

        [ObserversRpc(BufferLast = true, RunLocally = true)]
        private void SetAliveVisualStateObserversRpc(bool alive)
        {
            SetAliveVisualState(alive);
        }

        private void SetAliveVisualState(bool alive)
        {
            if (visuals == null)
            {
                visuals = GetComponent<HealthVisuals>();
            }

            visuals?.SetAlive(alive);
        }

        [ObserversRpc(BufferLast = true, RunLocally = true)]
        private void SetBodyScaleObserversRpc(float bodyScale)
        {
            SetBodyScale(bodyScale);
        }

        private void SetBodyScale(float bodyScale)
        {
            float clamped = Mathf.Clamp(bodyScale, 0.3f, 2f);
            transform.localScale = new Vector3(clamped, clamped, transform.localScale.z);
        }

        private static string FormatPosition(UnityEngine.Vector3 position)
        {
            return $"({position.x:0.00},{position.y:0.00})";
        }

        private void EnsureState()
        {
            if (state == null)
            {
                state = new HealthState();
            }
        }
    }
}
