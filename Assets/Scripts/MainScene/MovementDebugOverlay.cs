using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MovementDebugOverlay : MonoBehaviour
{
    public static MovementDebugOverlay Instance { get; private set; }

    [SerializeField] private KeyCode toggleKey = KeyCode.F5;
    [SerializeField] private Rect initialWindow = new Rect(15f, 200f, 460f, 520f);

    private Rect windowRect;
    private bool showWindow;
    private Vector2 scroll;

    private PlayerController playerController;
    private TrackController trackController;
    private PlayerGestureListener gestureListener;
    private RuntimeSpeedController speedController;
    private KinectManager kinectManager;

    private readonly Tuple<KinectGestures.Gestures, string>[] gestureEntries =
    {
        Tuple.Create(KinectGestures.Gestures.SwipeLeft, "Swipe Left"),
        Tuple.Create(KinectGestures.Gestures.SwipeRight, "Swipe Right"),
        Tuple.Create(KinectGestures.Gestures.SwipeUp, "Swipe Up"),
        Tuple.Create(KinectGestures.Gestures.Jump, "Jump"),
        Tuple.Create(KinectGestures.Gestures.Squat, "Squat"),
        Tuple.Create(KinectGestures.Gestures.Wave, "Wave"),
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null)
        {
            return;
        }

        var overlay = new GameObject("MovementDebugOverlay");
        overlay.AddComponent<MovementDebugOverlay>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        windowRect = initialWindow;
        SceneManager.sceneLoaded += HandleSceneLoaded;
        CacheReferences();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            Instance = null;
        }
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode loadMode)
    {
        CacheReferences();
    }

    private void CacheReferences()
    {
        playerController = FindObjectOfType<PlayerController>();
        trackController = FindObjectOfType<TrackController>();
        gestureListener = PlayerGestureListener.Instance ?? FindObjectOfType<PlayerGestureListener>();
        speedController = RuntimeSpeedController.Instance ?? FindObjectOfType<RuntimeSpeedController>();
        kinectManager = KinectManager.Instance ?? FindObjectOfType<KinectManager>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            showWindow = !showWindow;
            if (showWindow)
            {
                CacheReferences();
            }
        }

        if (showWindow)
        {
            if (playerController == null || trackController == null || gestureListener == null)
            {
                CacheReferences();
            }
        }
    }

    private void OnGUI()
    {
        if (!showWindow)
        {
            return;
        }

        windowRect = GUILayout.Window(GetInstanceID(), windowRect, DrawWindow, "Movement Debug Overlay");
    }

    private void DrawWindow(int id)
    {
        GUILayout.BeginVertical();

        DrawTrackingSummary();

        GUILayout.Space(8f);
        scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(420f));
        DrawMovementSection();
        GUILayout.Space(10f);
        DrawFlagSection();
        GUILayout.Space(10f);
        DrawActionSection();
        GUILayout.Space(10f);
        DrawGesturesSection();
        GUILayout.EndScrollView();

        GUILayout.Space(6f);
        GUILayout.Label($"Toggle with {toggleKey}");
        if (GUILayout.Button("Close"))
        {
            showWindow = false;
        }

        GUILayout.EndVertical();
        GUI.DragWindow(new Rect(0f, 0f, Screen.width, 25f));
    }

    private void DrawTrackingSummary()
    {
        bool kinectReady = kinectManager != null && kinectManager.IsInitialized();
        bool userDetected = kinectReady && kinectManager.IsUserDetected();
        long primaryUser = kinectReady ? kinectManager.GetPrimaryUserID() : 0;
        int usersTracked = kinectReady ? kinectManager.GetUsersCount() : 0;

        GUILayout.Label($"Kinect Ready: {FormatBool(kinectReady)}");
        GUILayout.Label($"Body Detected: {FormatBool(userDetected)} (primary ID {primaryUser})");
        if (kinectReady)
        {
            GUILayout.Label($"Users Tracked: {usersTracked}");
        }
        else
        {
            GUILayout.Label("Waiting for KinectManager initialization...");
        }
    }

    private void DrawMovementSection()
    {
        GUILayout.Label("Movement Metrics", GUIStyle.none);
        if (playerController == null)
        {
            GUILayout.Label("PlayerController not found.");
            return;
        }

        Vector3 pos = playerController.transform.position;
        GUILayout.Label($"Player Pos XYZ: {pos.x:0.00}, {pos.y:0.00}, {pos.z:0.00}");
        GUILayout.Label($"Lane Target Z: {playerController.TargetTrackPosition:0.00}");
        GUILayout.Label($"Distance To Lane: {playerController.DistanceToTarget:0.000} / {playerController.LaneArrivalThreshold:0.000} (margin {(playerController.LaneArrivalThreshold - playerController.DistanceToTarget):0.000})");
        GUILayout.Label($"Grounded: {FormatBool(playerController.IsGrounded)} | Arrived: {FormatBool(playerController.ArrivedOnTrack)} | Pending Shift: {FormatBool(playerController.HasPendingTrackChange)}");

        string inputMode = playerController.IsUsingKinectInput ? "Kinect" : "Keyboard";
        GUILayout.Label($"Input Mode: {inputMode} | Horizontal: {playerController.LastHorizontalInput:0.00} | Vertical: {playerController.LastVerticalInput:0.00}");

        if (trackController != null)
        {
            float effectiveSpeed = trackController.GetEffectiveSpeedPerSecond();
            float baseSpeed = trackController.currentSpeed;
            float runtimeMultiplier = 1f;
            if (speedController != null)
            {
                runtimeMultiplier = speedController.TargetRunSpeedMultiplier;
            }
            else if (Mathf.Abs(baseSpeed) > Mathf.Epsilon)
            {
                runtimeMultiplier = effectiveSpeed / baseSpeed;
            }
            GUILayout.Label($"Track Speed: base {baseSpeed:0.00} m/s | effective {effectiveSpeed:0.00} m/s | multiplier {runtimeMultiplier:0.00}x");
        }
        else
        {
            GUILayout.Label("TrackController not located.");
        }

        float targetGameSpeed = speedController != null ? speedController.TargetGameSpeed : Time.timeScale;
        GUILayout.Label($"Time Scale: live {Time.timeScale:0.00}x | target {targetGameSpeed:0.00}x");
    }

    private void DrawActionSection()
    {
        GUILayout.Label("Action Gates", GUIStyle.none);

        if (playerController == null)
        {
            GUILayout.Label("PlayerController not found.");
            return;
        }

        bool laneReady = playerController.ArrivedOnTrack && !playerController.HasPendingTrackChange;
        float laneMargin = playerController.LaneArrivalThreshold - playerController.DistanceToTarget;
        string laneDetails = $"dist margin: {laneMargin:0.000} (needs >= 0)";
        DrawActionRow("Lane Change", laneReady, laneDetails, playerController.IsUsingKinectInput ? "Gestures required" : "Keyboard horizontal input");

        bool jumpReady = playerController.IsGrounded && playerController.ArrivedOnTrack;
        string jumpDetails = $"grounded:{FormatBool(playerController.IsGrounded)} arrived:{FormatBool(playerController.ArrivedOnTrack)}";
        string jumpExtra = gestureListener ? $"cooldown frames: {gestureListener.JumpCooldownCounter} (CD active: {FormatBool(gestureListener.IsJumpCoolingDown)})" : "Gesture listener missing";
        DrawActionRow("Jump", jumpReady, jumpDetails, jumpExtra);

        bool squatReady = playerController.IsGrounded && playerController.ArrivedOnTrack;
        string squatExtra = gestureListener ? $"squat hold buffer: {gestureListener.SquatHoldTimeRemaining:0.00}s" : "Gesture listener missing";
        DrawActionRow("Squat", squatReady, $"grounded:{FormatBool(playerController.IsGrounded)} arrived:{FormatBool(playerController.ArrivedOnTrack)}", squatExtra);
    }

    private void DrawFlagSection()
    {
        GUILayout.Label("State Flags", GUIStyle.none);

        if (playerController != null)
        {
            GUILayout.Label($"Grounded: {FormatBool(playerController.IsGrounded)}");
            GUILayout.Label($"Arrived On Lane: {FormatBool(playerController.ArrivedOnTrack)} (distance {playerController.DistanceToTarget:0.000})");
            GUILayout.Label($"Pending Lane Shift: {FormatBool(playerController.HasPendingTrackChange)}");
            GUILayout.Label($"Using Kinect Input: {FormatBool(playerController.IsUsingKinectInput)}");
        }
        else
        {
            GUILayout.Label("PlayerController not found.");
        }

        if (gestureListener != null)
        {
            GUILayout.Label($"Jump Cooldown Active: {FormatBool(gestureListener.IsJumpCoolingDown)} | Frames left: {gestureListener.JumpCooldownCounter}");
            GUILayout.Label($"Squat Hold Buffer: {gestureListener.SquatHoldTimeRemaining:0.00}s");
        }
        else
        {
            GUILayout.Label("Gesture listener not found.");
        }
    }

    private void DrawGesturesSection()
    {
        GUILayout.Label("Gesture Signals", GUIStyle.none);

        if (gestureListener == null)
        {
            GUILayout.Label("Gesture listener not found.");
            return;
        }

        foreach (var entry in gestureEntries)
        {
            DrawGestureRow(entry.Item2, entry.Item1);
        }
    }

    private void DrawActionRow(string actionName, bool ready, string status, string extra)
    {
        GUILayout.Label($"{actionName}: {(ready ? "READY" : "BLOCKED")} | {status} | {extra}");
    }

    private void DrawGestureRow(string label, KinectGestures.Gestures gesture)
    {
        float progress = gestureListener.GetGestureProgress(gesture);
        bool flagged = gestureListener.PeekGesture(gesture);
        float remaining = Mathf.Clamp01(1f - progress);
        GUILayout.Label($"{label}: progress {(progress * 100f):0}% | remaining {(remaining * 100f):0}% | flagged {FormatBool(flagged)}");
    }

    private static string FormatBool(bool value)
    {
        return value ? "Yes" : "No";
    }
}
