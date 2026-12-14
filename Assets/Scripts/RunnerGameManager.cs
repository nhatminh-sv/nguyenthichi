
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunnerGameManager : MonoBehaviour
{
    public static RunnerGameManager I { get; private set; }

    public bool IsPlaying { get; private set; }
    public bool IsGameOver { get; private set; }
    public int Coins { get; private set; }
    public int Score => Mathf.FloorToInt(distanceTravelled * 2f) + Coins * 10;
    public float DistanceTravelled => distanceTravelled;
    public float ElapsedTime => elapsedTime;
    public float BestDistance { get; private set; }

    public float startingSpeed = 9f;
    public float speedIncreasePerSecond = 0.12f;
    public float maxSpeed = 22f;

    private float distanceTravelled;
    private float elapsedTime;
    private float currentSpeed;

    private TrackGenerator track;
    private ObstacleSpawner obstacles;
    private CoinSpawner coins;
    private RunnerUI ui;
    private PlayerController player;

    public float CurrentSpeed => currentSpeed;

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        BestDistance = PlayerPrefs.GetFloat("ER_BestDistance", 0f);
        currentSpeed = startingSpeed;
    }

    private void Start()
    {
        track = GetComponent<TrackGenerator>();
        obstacles = GetComponent<ObstacleSpawner>();
        coins = GetComponent<CoinSpawner>();
        ui = GetComponent<RunnerUI>();

        CreateWorld();
        ui.Build();
        ui.ShowStart();
    }

    private void Update()
    {
        if (!IsPlaying || IsGameOver) return;

        elapsedTime += Time.deltaTime;
        currentSpeed = Mathf.Min(
            maxSpeed,
            startingSpeed + elapsedTime * speedIncreasePerSecond
        );

        distanceTravelled += currentSpeed * Time.deltaTime;

        track?.Tick(currentSpeed);
        obstacles?.Tick(currentSpeed);
        coins?.Tick(currentSpeed);
        ui?.Refresh();

        if (InputEscapePressed()) TogglePause();
    }

    private bool InputEscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return UnityEngine.InputSystem.Keyboard.current != null &&
               UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    private void CreateWorld()
    {
        track?.Initialize();
        obstacles?.Initialize();
        coins?.Initialize();

        GameObject playerObject =
            GameObject.CreatePrimitive(PrimitiveType.Capsule);

        playerObject.name = "Runner Player";
        playerObject.transform.position = new Vector3(0, 1.05f, 0);
        playerObject.transform.localScale = new Vector3(0.8f, 1f, 0.8f);

        playerObject.GetComponent<Renderer>().material =
            MakeMaterial(new Color(1f, 0.35f, 0.12f));

        Destroy(playerObject.GetComponent<Collider>());

        CharacterController controller =
            playerObject.AddComponent<CharacterController>();

        controller.height = 1.8f;
        controller.radius = 0.38f;
        controller.center = Vector3.zero;

        player = playerObject.AddComponent<PlayerController>();

        Camera cam = Camera.main;

        if (cam == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cam = cameraObject.AddComponent<Camera>();
        }

        CameraFollow follow = cam.GetComponent<CameraFollow>();

        if (follow == null)
            follow = cam.gameObject.AddComponent<CameraFollow>();

        follow.SetTarget(playerObject.transform);

        cam.transform.position = new Vector3(0, 6, -9);
        cam.transform.rotation = Quaternion.Euler(18, 0, 0);

        if (FindFirstObjectByType<Light>() == null)
        {
            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();

            light.type = LightType.Directional;
            light.intensity = 1.2f;

            lightObject.transform.rotation =
                Quaternion.Euler(50, -30, 0);
        }
    }

    private Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.color = color;

        return material;
    }

    public void StartRun()
    {
        Coins = 0;
        distanceTravelled = 0;
        elapsedTime = 0;
        currentSpeed = startingSpeed;

        IsGameOver = false;
        IsPlaying = true;

        track.ResetWorld();
        obstacles.ResetWorld();
        coins.ResetWorld();
        player.ResetPlayer();

        Time.timeScale = 1f;
        ui.ShowPlaying();
    }

    public void AddCoin()
    {
        if (!IsPlaying || IsGameOver) return;

        Coins++;
        ui?.Refresh();
    }

    public void EndRun()
    {
        if (!IsPlaying || IsGameOver) return;

        IsGameOver = true;
        IsPlaying = false;

        if (distanceTravelled > BestDistance)
        {
            BestDistance = distanceTravelled;
            PlayerPrefs.SetFloat("ER_BestDistance", BestDistance);
            PlayerPrefs.Save();
        }

        ui?.ShowGameOver();
    }

    public void TogglePause()
    {
        if (!IsPlaying || IsGameOver) return;

        bool pause = Time.timeScale > 0;
        Time.timeScale = pause ? 0 : 1;

        ui?.ShowPause(pause);
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public static Material CreateColorMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.color = color;

        return material;
    }
}

