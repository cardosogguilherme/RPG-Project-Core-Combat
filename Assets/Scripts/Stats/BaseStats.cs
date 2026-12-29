using UnityEngine;

namespace RPG.Stats
{
    public class BaseStats : MonoBehaviour
    {
        [Range(1, 99)]
        [SerializeField] int startingLevel = 1;
        [SerializeField] CharacterClass characterClass = CharacterClass.Player;
        [SerializeField] Progression progression = null;

        public float GetHealth()
        {
            return progression.GetStat(Stats.Health, characterClass, startingLevel);
        }

        public float GetExperienceReward()
        {
            return progression.GetStat(Stats.ExperienceReward, characterClass, startingLevel);
        }
    }
}
