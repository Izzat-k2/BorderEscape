using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Provides a lightweight runtime UI to adjust global time scale and the runner's forward speed.
/// </summary>
public class RuntimeSpeedController : MonoBehaviour
{
    public static RuntimeSpeedController Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null)
        {
            return;
        }

        var speedController = new GameObject("RuntimeSpeedController");
        speedController.AddComponent<RuntimeSpeedController>();
    }

    [SerializeField] private KeyCode toggleKey = KeyCode.F3;
    [SerializeField] private float minGameSpeed = 0.05f;
    [SerializeField] private float maxGameSpeed = 2.5f;
    [SerializeField] private float minRunSpeedMultiplier = 0.05f;
    [SerializeField] private float maxRunSpeedMultiplier = 3f;

    private Rect windowRect = new Rect(20f, 20f, 280f, 160f);
    private bool showWindow;

    private float gameSpeed = 1f;
    private float runSpeedMultiplier = 1f;

    private TrackController trackCtrl;
    private PlayerController playerController;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += HandleSceneLoaded;
        CacheSceneReferences();

        ApplyGameSpeed(force: true);
        ApplyRunSpeed();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            Instance = null;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            showWindow = !showWindow;
            if (showWindow)
            {
                CacheSceneReferences();
            }
        }
    }

    private void OnGUI()
    {
        if (!showWindow)
        {
            return;
        }

        windowRect = GUI.Window(GetInstanceID(), windowRect, DrawWindow, "Speed Controls");
    }

    private void DrawWindow(int id)
    {
        GUILayout.Label($"Game Speed: {gameSpeed:0.00}x");
        float newGameSpeed = GUILayout.HorizontalSlider(gameSpeed, minGameSpeed, maxGameSpeed);
        if (!Mathf.Approximately(newGameSpeed, gameSpeed))
        {
            gameSpeed = newGameSpeed;
            ApplyGameSpeed();
        }

        GUILayout.Space(4f);
        GUILayout.Label($"Run Speed: {runSpeedMultiplier:0.00}x");
        float newRunMultiplier = GUILayout.HorizontalSlider(runSpeedMultiplier, minRunSpeedMultiplier, maxRunSpeedMultiplier);
        if (!Mathf.Approximately(newRunMultiplier, runSpeedMultiplier))
        {
            runSpeedMultiplier = newRunMultiplier;
            ApplyRunSpeed();
        }

        GUILayout.Space(6f);
        DrawInputModeToggle();

        GUILayout.Space(8f);
        GUILayout.Label($"Toggle panel with {toggleKey}");
        if (GUILayout.Button("Close"))
        {
            showWindow = false;
        }

        GUI.DragWindow(new Rect(0f, 0f, Screen.width, 20f));
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CacheSceneReferences();
        ApplyRunSpeed();
        if (Time.timeScale > 0f)
        {
            ApplyGameSpeed(force: true);
        }
    }

    private void CacheSceneReferences()
    {
        trackCtrl = FindObjectOfType<TrackController>();
        playerController = FindObjectOfType<PlayerController>();
    }

    private void ApplyRunSpeed()
    {
        trackCtrl?.SetRuntimeSpeedMultiplier(runSpeedMultiplier);
    }

    public void ApplyGameSpeed(bool force = false)
    {
        if (force || Time.timeScale > 0f)
        {
            Time.timeScale = gameSpeed;
        }
    }

    private void DrawInputModeToggle()
    {
        if (playerController == null)
        {
            GUILayout.Label("Input Mode: Player not found");
            return;
        }

        bool useKinect = playerController.IsUsingKinectInput;
        string label = useKinect ? "Input Mode: Kinect (gestures)" : "Input Mode: Keyboard (arrows/WASD)";
        bool newValue = GUILayout.Toggle(useKinect, label);
        if (newValue != useKinect)
        {
            playerController.SetInputMode(newValue);
        }
    }

    public float TargetGameSpeed => gameSpeed;
    public float TargetRunSpeedMultiplier => runSpeedMultiplier;
}
