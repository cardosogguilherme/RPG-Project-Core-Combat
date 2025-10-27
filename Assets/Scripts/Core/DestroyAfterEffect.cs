using UnityEngine;

namespace RPG.Core
{
    public class DestroyAfterEffect : MonoBehaviour
    {
        void Update()
        {
            var particleEffect = GetComponent<ParticleSystem>();
            if (particleEffect == null) return;

            if (!particleEffect.IsAlive())
            {
                Destroy(gameObject);
            }
        }
    }
}