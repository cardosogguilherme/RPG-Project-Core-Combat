namespace RPG.Stats
{
    using System.Linq;
    using UnityEngine;

    [CreateAssetMenu(fileName = "Progression", menuName = "Stats/New Progression", order = 0)]
    public class Progression : ScriptableObject
    {
        [SerializeField] ProgressionCharacterClass[] progressionCharacterClass = null;

        public float GetStat(Stats stat, CharacterClass characterClass, int level)
        {
            return progressionCharacterClass
                .FirstOrDefault(current => current.characterClass == characterClass)?.stats
                .FirstOrDefault(current => current.stat == stat).levels[level - 1] ?? 0;
        }


        [System.Serializable]
        class ProgressionCharacterClass
        {
            [SerializeField] public CharacterClass characterClass;
            [SerializeField] public ProgressionStat[] stats;
        }

        [System.Serializable]
        class ProgressionStat
        {
            public Stats stat;
            public float[] levels;
        }
    }
}