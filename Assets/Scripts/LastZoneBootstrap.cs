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
    private Material foliageMaterial;
    private Material barkMaterial;
    private Material stoneMaterial;
    private Material metalMaterial;
    private LastZonePlayerVitals playerVitals;
    private LastZoneMatchDirector matchDirector;

    private void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        ConfigureWorldRendering();
        CreateLighting();
        CreateArena();
        CreatePlayer();
        CreateBots();
        CreateMatchSystems();
        CreateSupplyPickups();
        CreateHud();
    }

    private void CreateLighting()
    {
        var sunObject = new GameObject("Sun");
        var sun = sunObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.35f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.82f;
        sun.color = new Color(1f, 0.94f, 0.82f);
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
        stoneMaterial = MakeMaterial(materialTemplate, new Color(0.28f, 0.31f, 0.29f));
        foliageMaterial = MakeMaterial(materialTemplate, new Color(0.12f, 0.28f, 0.16f));
        barkMaterial = MakeMaterial(materialTemplate, new Color(0.24f, 0.15f, 0.09f));
        metalMaterial = MakeMaterial(materialTemplate, new Color(0.18f, 0.22f, 0.24f));
        playerMaterial = MakeMaterial(materialTemplate, new Color(0.12f, 0.55f, 0.95f));
        botMaterial = MakeMaterial(materialTemplate, new Color(0.95f, 0.48f, 0.12f));

        if (groundRenderer != null)
            groundRenderer.sharedMaterial = groundMaterial;
        ApplySurfaceFinish(groundMaterial, 0f, 0.08f);
        ApplySurfaceFinish(coverMaterial, 0f, 0.18f);
        ApplySurfaceFinish(stoneMaterial, 0f, 0.12f);
        ApplySurfaceFinish(foliageMaterial, 0f, 0.05f);
        ApplySurfaceFinish(barkMaterial, 0f, 0.08f);
        ApplySurfaceFinish(metalMaterial, 0.65f, 0.55f);
        if (groundMaterial != null)
        {
            var terrainTexture = CreateTerrainTexture(256, arenaSeed);
            if (groundMaterial.HasProperty("_BaseMap")) groundMaterial.SetTexture("_BaseMap", terrainTexture);
            if (groundMaterial.HasProperty("_MainTex")) groundMaterial.SetTexture("_MainTex", terrainTexture);
            if (groundMaterial.HasProperty("_BaseMap")) groundMaterial.SetTextureScale("_BaseMap", new Vector2(8f, 8f));
            if (groundMaterial.HasProperty("_MainTex")) groundMaterial.SetTextureScale("_MainTex", new Vector2(8f, 8f));
        }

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
        CreateWorldDetails(random);
    }

    private void ConfigureWorldRendering()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.42f, 0.52f, 0.65f);
        RenderSettings.ambientEquatorColor = new Color(0.30f, 0.34f, 0.30f);
        RenderSettings.ambientGroundColor = new Color(0.12f, 0.14f, 0.12f);
        RenderSettings.ambientLight = new Color(0.48f, 0.52f, 0.56f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.62f, 0.70f, 0.75f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 55f;
        RenderSettings.fogEndDistance = 145f;
        var skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            var sky = new Material(skyShader);
            if (sky.HasProperty("_SunSize")) sky.SetFloat("_SunSize", 0.035f);
            if (sky.HasProperty("_AtmosphereThickness")) sky.SetFloat("_AtmosphereThickness", 1.15f);
            RenderSettings.skybox = sky;
        }
        QualitySettings.shadowDistance = 85f;
        QualitySettings.shadowResolution = ShadowResolution.High;
        QualitySettings.antiAliasing = 2;
    }

    private void CreateWorldDetails(System.Random random)
    {
        // Layered low-poly geometry gives the starter arena readable 3D landmarks
        // without relying on downloaded or copyrighted game assets.
        for (int i = 0; i < 18; i++)
        {
            float angle = (float)random.NextDouble() * Mathf.PI * 2f;
            float radius = Range(random, 24f, 37f);
            var position = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Environment Tree Trunk " + (i + 1);
            trunk.transform.position = position + Vector3.up * 1.15f;
            trunk.transform.localScale = new Vector3(0.32f, 1.15f, 0.32f);
            trunk.GetComponent<Renderer>().sharedMaterial = barkMaterial;
            var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = "Environment Tree Crown " + (i + 1);
            crown.transform.position = position + Vector3.up * 3.0f;
            crown.transform.localScale = new Vector3(2.3f, 2.7f, 2.3f);
            crown.GetComponent<Renderer>().sharedMaterial = foliageMaterial;
            var crownTop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crownTop.name = "Environment Tree Upper Canopy " + (i + 1);
            crownTop.transform.position = position + Vector3.up * 4.1f;
            crownTop.transform.localScale = Vector3.one * 1.65f;
            crownTop.GetComponent<Renderer>().sharedMaterial = foliageMaterial;
        }

        for (int i = 0; i < 26; i++)
        {
            float angle = (float)random.NextDouble() * Mathf.PI * 2f;
            float radius = Range(random, 8f, 37f);
            var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Terrain Rock " + (i + 1);
            rock.transform.position = new Vector3(Mathf.Cos(angle) * radius, 0.35f, Mathf.Sin(angle) * radius);
            rock.transform.localScale = new Vector3(Range(random, 0.7f, 1.8f), Range(random, 0.45f, 1.1f), Range(random, 0.8f, 1.7f));
            rock.transform.rotation = Quaternion.Euler(Range(random, -12f, 12f), Range(random, 0f, 360f), Range(random, -12f, 12f));
            rock.GetComponent<Renderer>().sharedMaterial = stoneMaterial;
        }

        CreateRuinedStructure(new Vector3(-19f, 0f, 11f), "Northwest Outpost");
        CreateRuinedStructure(new Vector3(20f, 0f, -16f), "Southeast Outpost");
    }

    private void CreateRuinedStructure(Vector3 origin, string structureName)
    {
        var building = GameObject.CreatePrimitive(PrimitiveType.Cube);
        building.name = structureName + " Main Building";
        building.transform.position = origin + new Vector3(0f, 1.7f, 0f);
        building.transform.localScale = new Vector3(7f, 3.4f, 5f);
        building.GetComponent<Renderer>().sharedMaterial = coverMaterial;

        for (int side = -1; side <= 1; side += 2)
        {
            var window = GameObject.CreatePrimitive(PrimitiveType.Cube);
            window.name = structureName + " Window Frame";
            window.transform.position = origin + new Vector3(side * 3.56f, 2.0f, 0f);
            window.transform.localScale = new Vector3(0.12f, 1.25f, 1.6f);
            window.GetComponent<Renderer>().sharedMaterial = metalMaterial;
        }

        var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = structureName + " Roof";
        roof.transform.position = origin + new Vector3(0f, 3.55f, 0f);
        roof.transform.localScale = new Vector3(7.5f, 0.3f, 5.5f);
        roof.GetComponent<Renderer>().sharedMaterial = metalMaterial;
    }

    private static Texture2D CreateTerrainTexture(int size, int seed)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGB24, true);
        texture.name = "LAST-ZONE Procedural Terrain";
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Trilinear;
        var random = new System.Random(seed);
        float[,] noise = new float[8, 8];
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                noise[x, y] = (float)random.NextDouble();
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n = noise[x * 8 / size, y * 8 / size];
                float fine = (float)(random.NextDouble() * 0.12 - 0.06);
                float shade = Mathf.Clamp(0.78f + n * 0.28f + fine, 0.65f, 1.08f);
                pixels[y * size + x] = new Color(0.20f * shade, 0.32f * shade, 0.16f * shade);
            }
        }
        texture.SetPixels(pixels);
        texture.Apply(true, true);
        return texture;
    }

    private static void ApplySurfaceFinish(Material material, float metallic, float smoothness)
    {
        if (material == null) return;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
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
        playerVitals = player.AddComponent<LastZonePlayerVitals>();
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
        matchDirector = matchObject.AddComponent<LastZoneMatchDirector>();
        matchDirector.Initialize(playerVitals);
    }

    private void CreateSupplyPickups()
    {
        var medicalMaterial = MakeMaterial(metalMaterial, new Color(0.12f, 0.85f, 0.42f));
        var shieldMaterial = MakeMaterial(metalMaterial, new Color(0.12f, 0.65f, 1f));
        var random = new System.Random(arenaSeed + 17);
        for (int i = 0; i < 12; i++)
        {
            var kind = i % 2 == 0 ? LastZonePickup.PickupKind.Medical : LastZonePickup.PickupKind.Shield;
            var pickup = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pickup.name = kind + " Supply " + (i + 1);
            pickup.transform.position = new Vector3(Range(random, -30f, 30f), 0.8f, Range(random, -30f, 30f));
            pickup.transform.localScale = Vector3.one * 0.65f;
            var renderer = pickup.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = kind == LastZonePickup.PickupKind.Medical ? medicalMaterial : shieldMaterial;
            var collider = pickup.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            pickup.AddComponent<LastZonePickup>().Initialize(GameObject.Find("Player").transform, kind);
        }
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

        var gameHud = canvasObject.AddComponent<LastZoneGameHUD>();
        gameHud.Initialize(statusText, playerVitals, matchDirector, botCount);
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
