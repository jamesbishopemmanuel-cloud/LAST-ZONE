using UnityEngine;

public sealed class LastZonePlayerVitals : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float maxShield = 50f;

    public float Health { get; private set; }
    public float Shield { get; private set; }
    public bool IsEliminated => Health <= 0f;

    private void Awake()
    {
        Health = maxHealth;
        Shield = 0f;
    }

    public void ApplyDamage(float amount)
    {
        if (IsEliminated || amount <= 0f) return;
        float absorbed = Mathf.Min(Shield, amount);
        Shield -= absorbed;
        Health = Mathf.Max(0f, Health - (amount - absorbed));
        if (IsEliminated) Debug.Log("LAST-ZONE: Player eliminated. Match over.");
    }

    public void RestoreHealth(float amount)
    {
        if (!IsEliminated) Health = Mathf.Min(maxHealth, Health + Mathf.Max(0f, amount));
    }

    public void RestoreShield(float amount)
    {
        if (!IsEliminated) Shield = Mathf.Min(maxShield, Shield + Mathf.Max(0f, amount));
    }
}
