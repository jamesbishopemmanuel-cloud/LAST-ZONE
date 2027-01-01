using UnityEngine;
using UnityEngine.UI;

public class LastZoneBootstrap : MonoBehaviour
{
    [SerializeField] private int botCount = 8;
    private Text statusText;

    private void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        RenderSettings.ambientLight = new Color(0.55f, 0.62f, 0.7f);
        CreateLighting();
        CreateArena();
        CreatePlayer();
        CreateBots();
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
        ground.GetComponent<Renderer>().material = MakeMaterial(new Color(0.18f, 0.38f, 0.24f));

        for (int i = 0; i < 24; i++)
        {
            float angle = Mathf.PI * 2f * i / 24f;
            float radius = Random.Range(17f, 34f);
            var cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cover.name = "Arena Cover " + (i + 1);
            cover.transform.position = new Vector3(Mathf.Cos(angle) * radius, 1.1f, Mathf.Sin(angle) * radius);
            cover.transform.localScale = new Vector3(Random.Range(2f, 4f), Random.Range(1.5f, 3f), Random.Range(2f, 4f));
            cover.GetComponent<Renderer>().material = MakeMaterial(new Color(0.35f, 0.39f, 0.34f));
        }
    }

    private void CreatePlayer()
    {
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);
        player.GetComponent<Renderer>().material = MakeMaterial(new Color(0.12f, 0.55f, 0.95f));
        Destroy(player.GetComponent<Collider>());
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
            float angle = Mathf.PI * 2f * i / botCount;
            var bot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bot.name = "Arena Bot " + (i + 1);
            bot.transform.position = new Vector3(Mathf.Cos(angle) * 12f, 1f, Mathf.Sin(angle) * 12f);
            bot.GetComponent<Renderer>().material = MakeMaterial(new Color(0.95f, 0.48f, 0.12f));
            Destroy(bot.GetComponent<Collider>());
            bot.AddComponent<CharacterController>();
            bot.AddComponent<LastZoneBotController>();
        }
    }

    private void CreateHud()
    {
        var canvasObject = new GameObject("Game HUD");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        var labelObject = new GameObject("Status");
        labelObject.transform.SetParent(canvasObject.transform, false);
        statusText = labelObject.AddComponent<Text>();
        statusText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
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
    }

    private static Material MakeMaterial(Color color)
    {
        var shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = color;
        return material;
    }
}
