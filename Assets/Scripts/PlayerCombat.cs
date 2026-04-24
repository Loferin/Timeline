using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private MusicConductor conductor;
    [SerializeField] private Health enemyHealth;
    [SerializeField] private ShieldController shield;
    [SerializeField] private float normalDamage = 10f;
    [SerializeField] private float tempoDamageMultiplier = 2f;
    [SerializeField] private float tempoWindowSeconds = 0.15f;
    [SerializeField] private GameManager gameManager;

    public void Attack()
    {
        if (conductor == null || enemyHealth == null) return;

        bool inTempo = conductor.IsInTempo(tempoWindowSeconds);
        float damage = inTempo ? normalDamage * tempoDamageMultiplier : normalDamage;

        enemyHealth.TakeDamage(damage);

        if (gameManager != null)
            gameManager.RegisterPlayerAttack(inTempo);
    }

    public void ActivateShield()
    {
        if (shield != null)
            shield.ActivateShield();
    }
}