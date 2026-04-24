using System.Collections;
using UnityEngine;

public class ShieldController : MonoBehaviour
{
    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private float shieldDuration = 2f;
    [SerializeField] private bool consumeOnHit = true;

    public bool IsActive { get; private set; }

    private Coroutine shieldRoutine;

    public void ActivateShield()
    {
        if (shieldRoutine != null)
            StopCoroutine(shieldRoutine);

        shieldRoutine = StartCoroutine(ShieldCoroutine());
    }

    private IEnumerator ShieldCoroutine()
    {
        IsActive = true;
        if (shieldVisual != null) shieldVisual.SetActive(true);

        yield return new WaitForSeconds(shieldDuration);

        IsActive = false;
        if (shieldVisual != null) shieldVisual.SetActive(false);

        shieldRoutine = null;
    }

    public void BreakShield()
    {
        if (shieldRoutine != null)
            StopCoroutine(shieldRoutine);

        IsActive = false;
        if (shieldVisual != null) shieldVisual.SetActive(false);
        shieldRoutine = null;
    }

    public bool AbsorbHit()
    {
        if (!IsActive) return false;

        if (consumeOnHit)
            BreakShield();

        return true;
    }
}