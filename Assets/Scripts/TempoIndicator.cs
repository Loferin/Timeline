using UnityEngine;
using UnityEngine.UI;

public class TempoIndicator : MonoBehaviour
{
    [SerializeField] private MusicConductor conductor;
    [SerializeField] private Image icon;
    [SerializeField] private float tempoWindowSeconds = 0.15f;

    private Color originalColor;

    private void Start()
    {
        if (icon != null)
            originalColor = icon.color;
    }

    private void Update()
    {
        if (conductor == null || icon == null) return;

        bool inTempo = conductor.IsInTempo(tempoWindowSeconds);

        Color c = originalColor;
        c.a = inTempo ? 1f : 0.2f;
        icon.color = c;
    }
}