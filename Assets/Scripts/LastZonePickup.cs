using UnityEngine;

public sealed class LastZonePickup : MonoBehaviour
{
    public enum PickupKind { Medical, Shield }

    [SerializeField] private PickupKind kind;
    [SerializeField] private float restoreAmount = 25f;
    [SerializeField] private float collectRadius = 1.8f;
    [SerializeField] private float spinSpeed = 75f;

    private Transform player;
    private LastZonePlayerVitals vitals;

    public void Initialize(Transform target, PickupKind pickupKind)
    {
        player = target;
        kind = pickupKind;
        vitals = target != null ? target.GetComponent<LastZonePlayerVitals>() : null;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        if (player == null || vitals == null) return;
        if ((player.position - transform.position).sqrMagnitude > collectRadius * collectRadius) return;

        if (kind == PickupKind.Medical) vitals.RestoreHealth(restoreAmount);
        else vitals.RestoreShield(restoreAmount);

        Debug.Log("LAST-ZONE: Collected " + kind + " supply.");
        Destroy(gameObject);
    }
}
