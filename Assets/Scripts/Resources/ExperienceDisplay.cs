namespace RPG.Resources
{
    using System;
    using TMPro;
    using UnityEngine;

    public class ExperienceDisplay : MonoBehaviour
    {
        Experience experience;

        private void Awake()
        {
            experience = GameObject.FindWithTag("Player").GetComponent<Experience>();
        }

        private void Update()
        {
            GetComponent<TMP_Text>().text = String.Format("{0:0}", experience.GetExperience());
        }
    }
}