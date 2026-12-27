using System;
using Newtonsoft.Json.Linq;
using RPG.Core;
using RPG.Resources;
using RPG.Saving;
using RPG.Stats;
using UnityEngine;

namespace RPG.Attributes
{
    public class Health : MonoBehaviour, ISaveable
    {
        [SerializeField] float healthPoints = 100f;
        bool isDead = false;
        float experience = 0f;

        private void Start()
        {
            healthPoints = GetComponent<BaseStats>().GetHealth();
            experience = GetComponent<BaseStats>().GetExperienceReward();
        }

        public bool IsDead
        {
            get { return isDead; }
        }

        public JToken CaptureAsJToken()
        {
            return JToken.FromObject(healthPoints);
        }

        public void RestoreFromJToken(JToken state)
        {
            healthPoints = state.ToObject<float>();
            if (healthPoints == 0)
            {
                Die();
            }
        }

        public void TakeDamage(GameObject instigator, float damage)
        {
            healthPoints = Mathf.Max(healthPoints - damage, 0);
            if (healthPoints == 0)
            {
                Die();
                AwardExperience(instigator);
            }
            print($"Health is now {healthPoints}");
        }

        private void AwardExperience(GameObject instigator)
        {
            var experienceComponent = instigator.GetComponent<Experience>();
            Debug.Log($"experienceComponent is != null = {experienceComponent != null}");
            Debug.Log($"award exp is {experience}");
            experienceComponent?.GainExperience(experience);
        }

        public float GetPercentage()
        {
            return 100 * (healthPoints / GetComponent<BaseStats>().GetHealth());
        }

        private void Die()
        {
            if (isDead) return;

            isDead = true;

            GetComponent<Animator>().SetTrigger("die");
            GetComponent<ActionScheduler>().CancelCurrentAction();

            // The tutorial ended up having a check on the Projectile class
            GetComponent<Collider>().enabled = false;
        }
    }
}