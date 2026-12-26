namespace RPG.Combat
{
    using System;
    using RPG.Attributes;
    using TMPro;
    using UnityEngine;

    public class EnemyHealthDisplay : MonoBehaviour
    {
        Health health;
        Fighter fighter;

        private void Awake()
        {
            fighter = GameObject.FindWithTag("Player").GetComponent<Fighter>();
        }

        private void Update()
        {
            health = fighter.GetTarget();

            GetComponent<TMP_Text>().text = health != null
                ? String.Format("{0:0}%", health.GetPercentage())
                : "N/A";
        }
    }
}