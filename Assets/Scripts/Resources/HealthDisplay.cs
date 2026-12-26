namespace RPG.Resources
{
    using System;
    using RPG.Attributes;
    using TMPro;
    using UnityEngine;

    public class EnemyHealthDisplay : MonoBehaviour
    {
        Health health;

        private void Awake()
        {
            health = GameObject.FindWithTag("Player").GetComponent<Health>();
        }

        private void Update()
        {
            GetComponent<TMP_Text>().text = String.Format("{0:0}%", health.GetPercentage());
        }
    }
}