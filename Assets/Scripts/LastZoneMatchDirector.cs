using UnityEngine;

/// <summary>
/// Original LAST-ZONE match loop foundation: timed match phases and a visible,
/// shrinking play area. This is a game-world boundary, not a real-world guide.
/// </summary>
public sealed class LastZoneMatchDirector : MonoBehaviour
{
    [Header("Match")]
    [SerializeField] private float matchDuration = 300f;
    [SerializeField] private float initialSafeRadius = 35f;
    [SerializeField] private float finalSafeRadius = 9f;
    [SerializeField] private float warningLeadTime = 20f;

    private float elapsed;
    private float nextWarningAt;
    private Transform zoneVisual;
    private bool matchEnded;
    private LastZonePlayerVitals playerVitals;
    private float nextZoneDamageAt;

    public void Initialize(LastZonePlayerVitals vitals)
    {
        playerVitals = vitals;
    }

    public float RemainingTime => Mathf.Max(0f, matchDuration - elapsed);
    public float SafeRadius { get; private set; }
    public bool MatchEnded => matchEnded;

    private void Start()
    {
        SafeRadius = initialSafeRadius;
        nextWarningAt = Mathf.Max(0f, matchDuration - warningLeadTime);
        CreateZoneVisual();
        Debug.Log("LAST-ZONE: Match started. Explore, collect supplies and stay inside the marked arena zone.");
    }

    private void Update()
    {
        if (matchEnded) return;

        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / Mathf.Max(1f, matchDuration));
        SafeRadius = Mathf.Lerp(initialSafeRadius, finalSafeRadius, progress);

        if (zoneVisual != null)
            zoneVisual.localScale = new Vector3(SafeRadius * 2f, 0.08f, SafeRadius * 2f);

        if (playerVitals != null && !playerVitals.IsEliminated)
        {
            bool outsideZone = new Vector2(playerVitals.transform.position.x, playerVitals.transform.position.z).magnitude > SafeRadius;
            if (outsideZone && Time.time >= nextZoneDamageAt)
            {
                playerVitals.ApplyDamage(5f);
                nextZoneDamageAt = Time.time + 1f;
            }
        }

        if (elapsed >= nextWarningAt && nextWarningAt > 0f)
        {
            Debug.Log("LAST-ZONE: The safe zone is shrinking. Move toward the highlighted area.");
            nextWarningAt = 0f;
        }

        if (elapsed >= matchDuration)
        {
            matchEnded = true;
            Debug.Log("LAST-ZONE: Match timer complete.");
        }
    }

    private void CreateZoneVisual()
    {
        var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        visual.name = "LAST-ZONE Safe Area Marker";
        visual.transform.SetParent(transform, false);
        visual.transform.localPosition = new Vector3(0f, 0.04f, 0f);
        visual.transform.localScale = new Vector3(initialSafeRadius * 2f, 0.04f, initialSafeRadius * 2f);

        var collider = visual.GetComponent<Collider>();
        if (collider != null) Destroy(collider);

        var shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        if (shader != null)
        {
            var material = new Material(shader);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", new Color(0.12f, 0.65f, 0.95f, 0.16f));
            else if (material.HasProperty("_Color"))
                material.SetColor("_Color", new Color(0.12f, 0.65f, 0.95f, 0.16f));
            visual.GetComponent<Renderer>().sharedMaterial = material;
        }

        zoneVisual = visual.transform;
    }
}
