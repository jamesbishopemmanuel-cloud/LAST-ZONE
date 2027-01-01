using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class LastZoneBootstrap : MonoBehaviour
{
    [SerializeField] private int botCount = 8;
    [SerializeField] private int arenaSeed = 42;

    private Text statusText;
    private Material groundMaterial;
    private Material coverMaterial;
    private Material playerMaterial;
    private Material botMaterial;

    private void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        RenderSettings.ambientLight = new Color(0.55f, 0.62f, 0.7f);
        CreateLighting();
        CreateArena();
        CreatePlayer();
        CreateBots();
        CreateMatchSystems();
        CreateHud();
    }

    private void CreateLighting()
    {
        var sunObject = new GameObject("Sun");
        var sun = sunObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sunObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
    }

    private void CreateArena()
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Arena Ground";
        ground.transform.position = new Vector3(0f, -0.5f, 0f);
        ground.transform.localScale = new Vector3(80f, 1f, 80f);

        var groundRenderer = ground.GetComponent<Renderer>();
        var materialTemplate = groundRenderer != null ? groundRenderer.sharedMaterial : null;
        if (materialTemplate == null)
        {
            Debug.LogError("LAST-ZONE: Could not obtain the primitive ground material template.");
        }

        groundMaterial = MakeMaterial(materialTemplate, new Color(0.18f, 0.38f, 0.24f));
        coverMaterial = MakeMaterial(materialTemplate, new Color(0.35f, 0.39f, 0.34f));
        playerMaterial = MakeMaterial(materialTemplate, new Color(0.12f, 0.55f, 0.95f));
        botMaterial = MakeMaterial(materialTemplate, new Color(0.95f, 0.48f, 0.12f));

        if (groundRenderer != null)
            groundRenderer.sharedMaterial = groundMaterial;

        var random = new System.Random(arenaSeed);
        for (int i = 0; i < 24; i++)
        {
            float angle = Mathf.PI * 2f * i / 24f;
            float radius = Range(random, 17f, 34f);
            float width = Range(random, 2f, 4f);
            float coverHeight = Range(random, 1.5f, 3f);
            float depth = Range(random, 2f, 4f);

            var cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cover.name = "Arena Cover " + (i + 1);
            cover.transform.position = new Vector3(
                Mathf.Cos(angle) * radius,
                coverHeight * 0.5f,
                Mathf.Sin(angle) * radius);
            cover.transform.localScale = new Vector3(width, coverHeight, depth);

            var coverRenderer = cover.GetComponent<Renderer>();
            if (coverRenderer != null)
                coverRenderer.sharedMaterial = coverMaterial;
        }

        CreateBoundaryWall("North Boundary", new Vector3(0f, 2f, 40.5f), new Vector3(82f, 4f, 1f));
        CreateBoundaryWall("South Boundary", new Vector3(0f, 2f, -40.5f), new Vector3(82f, 4f, 1f));
        CreateBoundaryWall("East Boundary", new Vector3(40.5f, 2f, 0f), new Vector3(1f, 4f, 80f));
        CreateBoundaryWall("West Boundary", new Vector3(-40.5f, 2f, 0f), new Vector3(1f, 4f, 80f));
    }

    private void CreateBoundaryWall(string objectName, Vector3 position, Vector3 scale)
    {
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = objectName;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        var wallRenderer = wall.GetComponent<Renderer>();
        if (wallRenderer != null)
            wallRenderer.sharedMaterial = coverMaterial;
    }

    private void CreatePlayer()
    {
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);
        var playerRenderer = player.GetComponent<Renderer>();
        if (playerRenderer != null)
            playerRenderer.sharedMaterial = playerMaterial;

        var primitiveCollider = player.GetComponent<Collider>();
        if (primitiveCollider != null)
        {
            primitiveCollider.enabled = false;
            Destroy(primitiveCollider);
        }

        var controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.42f;
        var playerController = player.AddComponent<LastZonePlayerController>();

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65f;
        cameraObject.AddComponent<AudioListener>();
        var follow = cameraObject.AddComponent<LastZoneCamera>();
        follow.SetTarget(player.transform);
        playerController.SetCamera(cameraObject.transform);
    }

    private void CreateBots()
    {
        for (int i = 0; i < botCount; i++)
        {
            float angle = botCount > 0 ? Mathf.PI * 2f * i / botCount : 0f;
            var bot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bot.name = "Arena Bot " + (i + 1);
            bot.transform.position = new Vector3(Mathf.Cos(angle) * 12f, 1f, Mathf.Sin(angle) * 12f);
            var botRenderer = bot.GetComponent<Renderer>();
            if (botRenderer != null)
                botRenderer.sharedMaterial = botMaterial;

            var primitiveCollider = bot.GetComponent<Collider>();
            if (primitiveCollider != null)
            {
                primitiveCollider.enabled = false;
                Destroy(primitiveCollider);
            }

            bot.AddComponent<CharacterController>();
            bot.AddComponent<LastZoneBotController>();
        }
    }

    private void CreateMatchSystems()
    {
        var matchObject = new GameObject("LAST-ZONE Match Director");
        matchObject.AddComponent<LastZoneMatchDirector>();
    }

    private void CreateHud()
    {
        var canvasObject = new GameObject("Game HUD");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        var labelObject = new GameObject("Status");
        labelObject.transform.SetParent(canvasObject.transform, false);
        statusText = labelObject.AddComponent<Text>();
        statusText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (statusText.font == null)
            Debug.LogError("LAST-ZONE: Unity's LegacyRuntime.ttf built-in font was not available.");
        statusText.fontSize = 24;
        statusText.color = Color.white;
        statusText.text = "LAST-ZONE  |  SURVIVAL ARENA\nExplore the arena • Opponents: " + botCount;
        var rect = statusText.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(24f, -24f);
        rect.sizeDelta = new Vector2(600f, 100f);

        LastZoneTouchControls.Create(canvas);

        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
#if ENABLE_LEGACY_INPUT_MANAGER
            eventSystemObject.AddComponent<StandaloneInputModule>();
#else
            Debug.LogWarning("LAST-ZONE: No EventSystem existed, but StandaloneInputModule was skipped because the Legacy Input Manager is disabled. Configure a compatible input module before relying on UI pointer input.");
#endif
        }
    }

    private static Material MakeMaterial(Material template, Color color)
    {
        if (template == null)
            return null;

        var material = new Material(template);
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        else if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        else
            material.color = color;

        return material;
    }

    private static float Range(System.Random random, float minimum, float maximum)
    {
        return minimum + (float)random.NextDouble() * (maximum - minimum);
    }
}
