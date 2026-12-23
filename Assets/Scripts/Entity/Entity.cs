using System.Collections.Generic;
using System.Linq;
using ASimpleRoguelike.StatusEffects;
using UnityEngine;

namespace ASimpleRoguelike.Entity {
    public class Entity : MonoBehaviour {
        public Health health;
        public AudioSource hurtSound;
        protected Rigidbody2D rb;

        public FactionData faction;

        public StatusEffectDisplay statusEffectDisplay;

        public List<StatusEffect> effects = new();

        #region Invulnerability
        public float invulnerabilityDuration = 0.5f;
        [SerializeField]
        protected float nextInvulnerabilityTime = 0f;
        #endregion

        public virtual void UpdateOther() {}

        public void Update() {
            UpdateOther();
            if (GlobalGameData.isPaused) {
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0;
                return;
            } else {
                UpdateAI();
            }
        }

        public virtual void UpdateAI() {
            for (int i = effects.Count - 1; i >= 0 ; --i) {
                if (effects[i].Update(Time.deltaTime, this)) {
                    effects.RemoveAt(i);
                }
            }
        }

        public void AddStatusEffect(StatusEffectData effect) {
            int ine = effects.FindIndex(X => X.statusEffect.name == effect.name);
            if (ine != -1) {
                if (effects[ine].timer < effect.time) {
                    effects[ine].Delete();
                    effects.RemoveAt(ine);
                } else {
                    return;
                }
            }
            effects.Add(new StatusEffect(effect));
            effects.Last().Apply(this);
            if (statusEffectDisplay != null) {
                effects.Last().icon = statusEffectDisplay.Add(effects.Last());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="amount">The amount of damage to do, note, this should be negative to deal actual damage.</param>
        /// <param name="ignoreInvulnerability">Whether or not to ignore invulnerability</param>
        public void DirectDamage(int amount, bool ignoreInvulnerability = false) {
            if (!ignoreInvulnerability && Time.time < nextInvulnerabilityTime) {
                return;
            }

            //Debug.Log("Direct damage: " + amount + " ignoreInvulnerability: " + ignoreInvulnerability);

            health.ChangeHealth(amount);

            if (!ignoreInvulnerability) {
                nextInvulnerabilityTime = Time.time + invulnerabilityDuration;
            }

            if (hurtSound != null) {
                hurtSound.Play();
            }
        }
    }
}