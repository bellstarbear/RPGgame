using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public int healAmount = 25;
    public int expAmount = 15;

    private void OnTriggerEnter(Collider other)
    {
        PlayerStatsAndCombat stats = other.GetComponentInParent<PlayerStatsAndCombat>();
        if (stats == null) return;

        stats.Heal(healAmount);
        stats.AddExp(expAmount);
        Destroy(gameObject);
    }
}