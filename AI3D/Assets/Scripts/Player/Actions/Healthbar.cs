using UnityEngine;
using UnityEngine.UI;
using static Unity.Collections.AllocatorManager;

public class Healthbar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private PlayerHealth playerHealth;

    private float lastHealth;

    void Start()
    {
        // Se non è assegnato manualmente, cerca il PlayerHealth nella scena
        if (playerHealth == null)
        {
            playerHealth = FindObjectOfType<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            // Ottieni il valore iniziale della salute
            var max = GetMaxHealth();
            var current = GetCurrentHealth();

            slider.maxValue = max;
            slider.value = current;
            lastHealth = current;
        }
        else
        {
            Debug.LogWarning("Healthbar: Nessun PlayerHealth trovato nella scena!");
        }
    }

    void Update()
    {
        if (playerHealth == null) return;

        float current = GetCurrentHealth();

        // Aggiorna solo se la vita è cambiata
        if (Mathf.Abs(current - lastHealth) > 0.01f)
        {
            slider.value = current;
            lastHealth = current;
        }
    }

    // Usa la reflection per leggere i valori privati di PlayerHealth
    private float GetCurrentHealth()
    {
        var field = typeof(PlayerHealth).GetField("currentHealth",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        return (float)field.GetValue(playerHealth);
    }

    private float GetMaxHealth()
    {
        var field = typeof(PlayerHealth).GetField("maxHealth",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        return (float)field.GetValue(playerHealth);
    }
}


