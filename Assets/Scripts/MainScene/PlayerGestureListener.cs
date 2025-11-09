
using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine.UI;

//using Windows.Kinect;


/// <summary>
/// 
/// </summary>
public class PlayerGestureListener : MonoBehaviour, KinectGestures.GestureListenerInterface
{
    [Tooltip("GUI-Text to display gesture-listener messages and gesture information.")]
    public Text gestureInfo;

    // singleton instance of the class
    private static PlayerGestureListener instance = null;

    // internal variables to track if progress message has been displayed
    private bool progressDisplayed;
    private float progressGestureTime;

    // whether the needed gesture has been detected or not
    private bool swipeLeft;
    private bool swipeRight;
    private bool swipeUp;
    private bool run;
    private bool squat;
    private bool leanLeft;
    private bool psi;
    private bool jump;
    private float lastJumpStrength = 0f;
    private bool wave;

    private bool IsJumpCD = false;
    //the interval between jump and squat
    private int jump_count = 10;

    [Header("Squat Hold Tuning")]
    [SerializeField]
    private float squatHoldGraceSeconds = 0.25f;
    private float lastSquatSignalTime = -1f;
    private readonly Dictionary<KinectGestures.Gestures, float> gestureProgress = new Dictionary<KinectGestures.Gestures, float>();
    private readonly Dictionary<KinectGestures.Gestures, float> gestureProgressTimestamp = new Dictionary<KinectGestures.Gestures, float>();
    private const float gestureProgressHoldSeconds = 1.5f;


    /// <summary>
    /// Gets the singleton PlayerGestureListener instance.
    /// </summary>
    /// <value>The PlayerGestureListener instance.</value>
    public static PlayerGestureListener Instance
    {
        get
        {
            return instance;
        }
    }

    public float GetGestureProgress(KinectGestures.Gestures gesture)
    {
        if (gestureProgress.TryGetValue(gesture, out float value))
        {
            if (!gestureProgressTimestamp.TryGetValue(gesture, out float timestamp) ||
                (Time.realtimeSinceStartup - timestamp) <= gestureProgressHoldSeconds)
            {
                return value;
            }
        }

        return 0f;
    }

    public bool PeekGesture(KinectGestures.Gestures gesture)
    {
        switch (gesture)
        {
            case KinectGestures.Gestures.SwipeLeft:
                return swipeLeft;
            case KinectGestures.Gestures.SwipeRight:
                return swipeRight;
            case KinectGestures.Gestures.SwipeUp:
                return swipeUp;
            case KinectGestures.Gestures.Run:
                return run;
            case KinectGestures.Gestures.Squat:
                return squat;
            case KinectGestures.Gestures.LeanLeft:
                return leanLeft;
            case KinectGestures.Gestures.Psi:
                return psi;
            case KinectGestures.Gestures.Jump:
                return jump;
            case KinectGestures.Gestures.Wave:
                return wave;
            default:
                return false;
        }
    }

    public bool IsJumpCoolingDown => IsJumpCD;
    public int JumpCooldownCounter => jump_count;
    public float SquatHoldTimeRemaining
    {
        get
        {
            if (!squat || lastSquatSignalTime < 0f)
            {
                return 0f;
            }

            return Mathf.Max(0f, squatHoldGraceSeconds - (Time.realtimeSinceStartup - lastSquatSignalTime));
        }
    }

    public bool IsRun()
    {
        if (run)
        {
            run = false;
            return true;
        }
        return false;
    }

    public bool IsWave()
    {
        if (wave)
        {
            wave = false;
            return true;
        }
        return false;
    }

    public bool IsSquat()
    {
        if (squat)
        {
            IsJumpCD = true;
            return true;
        }
        return false;
    }

    public bool IsLeanLeft()
    {
        if (leanLeft)
        {
            leanLeft = false;
            return true;
        }
        return false;
    }

    public bool IsPsi()
    {
        if (psi)
        {
            psi = false;
            return true;
        }
        return false;
    }

    public bool IsSwipeLeft()
    {
        if (swipeLeft)
        {
            swipeLeft = false;
            return true;
        }

        return false;
    }

    public bool IsSwipeRight()
    {
        if (swipeRight)
        {
            swipeRight = false;
            return true;
        }

        return false;
    }

    public bool IsSwipeUp()
    {
        if (swipeUp)
        {
            swipeUp = false;
            return true;
        }

        return false;
    }

    public bool IsJump()
    {
        if (jump)
        {
            jump = false;
            if (!IsJumpCD)
            {
                IsJumpCD = true;
                return true;
            }
        }
        return false;
    }
    /// <summary>
    /// Invoked when a new user is detected. Here you can start gesture tracking by invoking KinectManager.DetectGesture()-function.
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="userIndex">User index</param>
    public void UserDetected(long userId, int userIndex)
    {
        // the gestures are allowed for the primary user only
        KinectManager manager = KinectManager.Instance;
        if (!manager || (userId != manager.GetPrimaryUserID()))
            return;

        // detect these user specific gestures
        manager.DetectGesture(userId, KinectGestures.Gestures.SwipeLeft);
        manager.DetectGesture(userId, KinectGestures.Gestures.SwipeRight);
        manager.DetectGesture(userId, KinectGestures.Gestures.SwipeUp);
        manager.DetectGesture(userId, KinectGestures.Gestures.Run);
        manager.DetectGesture(userId, KinectGestures.Gestures.Squat);
        manager.DetectGesture(userId, KinectGestures.Gestures.Jump);
        manager.DetectGesture(userId, KinectGestures.Gestures.LeanLeft);
        manager.DetectGesture(userId, KinectGestures.Gestures.Wave);
        manager.DetectGesture(userId, KinectGestures.Gestures.Psi);

        if (gestureInfo != null)
        {
            gestureInfo.GetComponent<Text>().text = "Swipe left, right or up to change the slides.";
        }
    }

    /// <summary>
    /// Invoked when a user gets lost. All tracked gestures for this user are cleared automatically.
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="userIndex">User index</param>
    public void UserLost(long userId, int userIndex)
    {
        // the gestures are allowed for the primary user only
        KinectManager manager = KinectManager.Instance;
        if (!manager || (userId != manager.GetPrimaryUserID()))
            return;

        if (gestureInfo != null)
        {
            gestureInfo.GetComponent<Text>().text = string.Empty;
        }
    }

    /// <summary>
    /// Invoked when a gesture is in progress.
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="userIndex">User index</param>
    /// <param name="gesture">Gesture type</param>
    /// <param name="progress">Gesture progress [0..1]</param>
    /// <param name="joint">Joint type</param>
    /// <param name="screenPos">Normalized viewport position</param>
    public void GestureInProgress(long userId, int userIndex, KinectGestures.Gestures gesture,
                                  float progress, KinectInterop.JointType joint, Vector3 screenPos)
    {
        // the gestures are allowed for the primary user only
        KinectManager manager = KinectManager.Instance;
        if (!manager || (userId != manager.GetPrimaryUserID()))
            return;

        SetGestureProgress(gesture, progress);

        if ((gesture == KinectGestures.Gestures.ZoomOut || gesture == KinectGestures.Gestures.ZoomIn) && progress > 0.5f)
        {
            if (gestureInfo != null)
            {
                string sGestureText = string.Format("{0} - {1:F0}%", gesture, screenPos.z * 100f);
                gestureInfo.GetComponent<Text>().text = sGestureText;
                progressDisplayed = true;
                progressGestureTime = Time.realtimeSinceStartup;
            }
        }
        else if ((gesture == KinectGestures.Gestures.Wheel || gesture == KinectGestures.Gestures.LeanLeft ||
                 gesture == KinectGestures.Gestures.LeanRight) && progress > 0.5f)
        {
            if (gestureInfo != null)
            {
                string sGestureText = string.Format("{0} - {1:F0} degrees", gesture, screenPos.z);
                gestureInfo.GetComponent<Text>().text = sGestureText;
                progressDisplayed = true;
                progressGestureTime = Time.realtimeSinceStartup;
            }
        }
        else if (gesture == KinectGestures.Gestures.Run && progress > 0.5f)
        {
            if (gestureInfo != null)
            {
                string sGestureText = string.Format("{0} - progress: {1:F0}%", gesture, progress * 100);
                gestureInfo.GetComponent<Text>().text = sGestureText;
                progressDisplayed = true;
                progressGestureTime = Time.realtimeSinceStartup;
            }
        }
        else if (gesture == KinectGestures.Gestures.Wave && progress > 0.5f)
        {
            if (gestureInfo != null)
            {
                string sGestureText = string.Format("{0} - progress: {1:F0}%", gesture, progress * 100);
                gestureInfo.GetComponent<Text>().text = sGestureText;
                wave = true;
                progressDisplayed = true;
                progressGestureTime = Time.realtimeSinceStartup;
            }
        }
        else if (gesture == KinectGestures.Gestures.Squat && progress > 0.3f)
        {
            squat = true;
            lastSquatSignalTime = Time.realtimeSinceStartup;
        }
        else if (gesture == KinectGestures.Gestures.Jump)
        {
            if (progress >= 0.65f && lastJumpStrength < 0.65f)
            {
                jump = true;
            }
            lastJumpStrength = progress;
            if (progress < 0.2f)
            {
                lastJumpStrength = 0f;
            }
        }
    }

    /// <summary>
    /// Invoked if a gesture is completed.
    /// </summary>
    /// <returns>true</returns>
    /// <c>false</c>
    /// <param name="userId">User ID</param>
    /// <param name="userIndex">User index</param>
    /// <param name="gesture">Gesture type</param>
    /// <param name="joint">Joint type</param>
    /// <param name="screenPos">Normalized viewport position</param>
    public bool GestureCompleted(long userId, int userIndex, KinectGestures.Gestures gesture,
                                  KinectInterop.JointType joint, Vector3 screenPos)
    {
        // the gestures are allowed for the primary user only
        KinectManager manager = KinectManager.Instance;
        if (!manager || (userId != manager.GetPrimaryUserID()))
            return false;

        if (gestureInfo != null)
        {
            string sGestureText = gesture + " detected";
            gestureInfo.GetComponent<Text>().text = sGestureText;
        }

        if (gesture == KinectGestures.Gestures.SwipeLeft)
        {
            swipeLeft = true;
        }
        else if (gesture == KinectGestures.Gestures.SwipeRight)
        {
            swipeRight = true;
        }
        else if (gesture == KinectGestures.Gestures.SwipeUp)
        {
            swipeUp = true;
        }
        else if (gesture == KinectGestures.Gestures.Psi)
        {
            psi = true;
        }
        else if (gesture == KinectGestures.Gestures.Squat)
        {
            squat = true;
            lastSquatSignalTime = Time.realtimeSinceStartup;
        }
        else if (gesture == KinectGestures.Gestures.Jump)
        {
            jump = true;
        }

        SetGestureProgress(gesture, 1f);

        return true;
    }

    /// <summary>
    /// Invoked if a gesture is cancelled.
    /// </summary>
    /// <returns>true</returns>
    /// <c>false</c>
    /// <param name="userId">User ID</param>
    /// <param name="userIndex">User index</param>
    /// <param name="gesture">Gesture type</param>
    /// <param name="joint">Joint type</param>
    public bool GestureCancelled(long userId, int userIndex, KinectGestures.Gestures gesture,
                                  KinectInterop.JointType joint)
    {
        // the gestures are allowed for the primary user only
        KinectManager manager = KinectManager.Instance;
        if (!manager || (userId != manager.GetPrimaryUserID()))
            return false;

        if (progressDisplayed)
        {
            progressDisplayed = false;

            if (gestureInfo != null)
            {
                gestureInfo.GetComponent<Text>().text = String.Empty;
            }
        }

        if (gesture == KinectGestures.Gestures.Squat)
        {
            squat = false;
            lastSquatSignalTime = -1f;
        }

        SetGestureProgress(gesture, 0f);

        return true;
    }


    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (progressDisplayed && ((Time.realtimeSinceStartup - progressGestureTime) > 2f))
        {
            progressDisplayed = false;
            gestureInfo.GetComponent<Text>().text = String.Empty;

            Debug.Log("Forced progress to end.");
        }
        if (squat && lastSquatSignalTime >= 0f)
        {
            if ((Time.realtimeSinceStartup - lastSquatSignalTime) > squatHoldGraceSeconds)
            {
                squat = false;
                lastSquatSignalTime = -1f;
            }
        }
        if (IsJumpCD && !squat)
        {
            jump_count--;
        }
        if (jump_count < 0)
        {
            jump_count = 10;
            IsJumpCD = false;
        }

        DecayGestureProgress();
    }

    private void SetGestureProgress(KinectGestures.Gestures gesture, float progressValue)
    {
        float clamped = Mathf.Clamp01(progressValue);
        if (clamped <= 0f)
        {
            if (gestureProgress.ContainsKey(gesture))
            {
                gestureProgress.Remove(gesture);
                gestureProgressTimestamp.Remove(gesture);
            }
            return;
        }

        gestureProgress[gesture] = clamped;
        gestureProgressTimestamp[gesture] = Time.realtimeSinceStartup;
    }

    private void DecayGestureProgress()
    {
        if (gestureProgress.Count == 0)
        {
            return;
        }

        var tempKeys = new List<KinectGestures.Gestures>(gestureProgress.Keys);
        foreach (var gesture in tempKeys)
        {
            if (!gestureProgressTimestamp.TryGetValue(gesture, out float timestamp))
            {
                continue;
            }

            float age = Time.realtimeSinceStartup - timestamp;
            if (age > gestureProgressHoldSeconds)
            {
                float newValue = Mathf.MoveTowards(gestureProgress[gesture], 0f, Time.deltaTime);
                if (newValue <= 0.001f)
                {
                    gestureProgress.Remove(gesture);
                    gestureProgressTimestamp.Remove(gesture);
                }
                else
                {
                    gestureProgress[gesture] = newValue;
                }
            }
        }
    }

}
