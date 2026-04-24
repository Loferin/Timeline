using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Slider slider;

    private void Start()
    {
        if (health == null || slider == null) return;

        slider.minValue = 0f;
        slider.maxValue = health.MaxHealth;
        slider.value = health.CurrentHealth;

        health.OnHealthChanged.AddListener(UpdateBar);
    }

    private void UpdateBar(float current, float max)
    {
        if (slider == null) return;

        slider.maxValue = max;
        slider.value = current;
    }
}