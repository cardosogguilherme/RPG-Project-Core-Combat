namespace RPG.Stats
{
    using System.Linq;
    using UnityEngine;

    [CreateAssetMenu(fileName = "Progression", menuName = "Stats/New Progression", order = 0)]
    public class Progression : ScriptableObject
    {
        [SerializeField] ProgressionCharacterClass[] progressionCharacterClass = null;

        public float GetHealth(CharacterClass characterClass, int level)
        {
            foreach (var progressionClass in progressionCharacterClass)
            {
                if (progressionClass.characterClass == characterClass)
                {
                    return progressionClass.stats
                    .First(current => current.stat == Stats.Health).levels[level - 1];
                }
            }

            return 0;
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