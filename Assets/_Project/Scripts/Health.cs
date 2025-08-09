using UnityEngine;
using UnityEngine.UI;

namespace Platformer {
    public class Health : MonoBehaviour {
        [SerializeField] int maxHealth = 100;
        [SerializeField] FloatEventChannel playerHealthChannel;

        [SerializeField] Slider healthSlider;

        int currentHealth;
        
        public bool IsDead => currentHealth <= 0;
        
        void Awake() {
            currentHealth = maxHealth;

            healthSlider.maxValue = maxHealth;
            UpdateHealthBar();
        }

        void Start() {
            PublishHealthPercentage();
        }
        
        public void TakeDamage(int damage) {
            currentHealth -= damage;
            UpdateHealthBar();
            PublishHealthPercentage();
        }

        void PublishHealthPercentage() {
            if (playerHealthChannel != null)
                playerHealthChannel.Invoke(currentHealth / (float) maxHealth);
        }

        void UpdateHealthBar()
        {
            if (healthSlider == null)
                return;

            healthSlider.value = currentHealth;
        }
    }
}