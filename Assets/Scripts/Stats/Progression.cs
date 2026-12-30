namespace RPG.Stats
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    [CreateAssetMenu(fileName = "Progression", menuName = "Stats/New Progression", order = 0)]
    public class Progression : ScriptableObject
    {
        [SerializeField] ProgressionCharacterClass[] progressionCharacterClass = null;
        Dictionary<CharacterClass, Dictionary<Stats, float[]>> lookupTable = null;

        public float GetStat(Stats stat, CharacterClass characterClass, int level)
        {
            BuildLookup();

            float[] levels = lookupTable[characterClass][stat];

            if (levels.Length < level) return 0;

            return levels[level - 1];

            // return progressionCharacterClass
            //     .FirstOrDefault(current => current.characterClass == characterClass)?.stats
            //     .FirstOrDefault(current => current.stat == stat).levels[level - 1] ?? 0;
        }

        private void BuildLookup()
        {
            if (lookupTable != null) return;
            lookupTable = new Dictionary<CharacterClass, Dictionary<Stats, float[]>>();

            foreach (ProgressionCharacterClass currentProgressionCharClass in progressionCharacterClass)
            {
                var statsLookup = new Dictionary<Stats, float[]>();

                foreach (var currentProgressionStats in currentProgressionCharClass.stats)
                {
                    statsLookup[currentProgressionStats.stat] = currentProgressionStats.levels;
                }

                lookupTable[currentProgressionCharClass.characterClass] = statsLookup;
            }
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