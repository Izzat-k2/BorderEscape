using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    private GameObject pausedMenu;
    private GameObject restartMenu;

    private TrackController trackCtrl;
    private RuntimeSpeedController runtimeSpeedCtrl;
    private PlayerController playerController;

    private PlayerGestureListener gestureListener;
    private bool isPause = false;
    private bool isRestart = false;
    private bool isKinectGateActive = false;
    private void Awake()
    {
        trackCtrl = GameObject.Find("TrackController").GetComponent<TrackController>();
        runtimeSpeedCtrl = RuntimeSpeedController.Instance ?? FindObjectOfType<RuntimeSpeedController>();
        playerController = FindObjectOfType<PlayerController>();

        pausedMenu = GameObject.Find("PausedMenu");
        pausedMenu.SetActive(false);

        restartMenu = GameObject.Find("RestartMenu");
        restartMenu.SetActive(false);
    }

    void Start()
    {
        // get the gestures listener
        gestureListener = PlayerGestureListener.Instance;
    }

    void Update()
    {
        if (!gestureListener)
        {
            gestureListener = PlayerGestureListener.Instance;
            if (!gestureListener)
                return;
        }

        if (isRestart)
        {
            if (gestureListener.IsJump())
            {
                Restart();
            }
            return;
        }

        if (HandleKinectPresenceGate())
            return;

        if (gestureListener.IsSwipeUp())
        {
            if (!isPause)
            {
                Pause();

            }
            else
            {
                Continue();

            }
        }
    }

    //游戏结束调用的函数
    public void Gameover()
    {
        Time.timeScale = 0;

        trackCtrl.Stop();

        restartMenu.SetActive(true);
        isRestart = true;
    }

    //游戏暂停调研的函数
    public void Pause()
    {
        isPause = true;
        Time.timeScale = 0;

        trackCtrl.Stop();

        pausedMenu.SetActive(true);
    }

    //游戏继续调研的函数
    public void Continue()
    {
        isPause = false;
        ApplyRuntimeGameSpeed();

        trackCtrl.Continue();

        pausedMenu.SetActive(false);
    }

    //游戏重新开始调用的游戏
    public void Restart() {
        isRestart = false;

        if (restartMenu != null)
        {
            restartMenu.SetActive(false);
        }

        var currentScene = SceneManager.GetActiveScene();
        string sceneName = string.IsNullOrEmpty(currentScene.name) ? "main" : currentScene.name;
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);

        ApplyRuntimeGameSpeed();
    }
    //退出游戏
    public void Exit() {
        Application.Quit();
    }

    private void ApplyRuntimeGameSpeed()
    {
        if (runtimeSpeedCtrl == null)
        {
            runtimeSpeedCtrl = RuntimeSpeedController.Instance ?? FindObjectOfType<RuntimeSpeedController>();
        }

        if (runtimeSpeedCtrl != null)
        {
            runtimeSpeedCtrl.ApplyGameSpeed(force: true);
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    private bool HandleKinectPresenceGate()
    {
        if (playerController == null || !playerController.IsUsingKinectInput)
        {
            if (isKinectGateActive)
            {
                isKinectGateActive = false;
                ApplyRuntimeGameSpeed();
                trackCtrl.Continue();
            }

            return false;
        }

        KinectManager km = KinectManager.Instance;
        bool userDetected = km && km.IsInitialized() && km.IsUserDetected();

        if (userDetected)
        {
            if (isKinectGateActive)
            {
                isKinectGateActive = false;
                ApplyRuntimeGameSpeed();
                trackCtrl.Continue();
            }

            return false;
        }

        if (!isKinectGateActive)
        {
            isKinectGateActive = true;
            trackCtrl.Stop();
            Time.timeScale = 0f;
            Debug.Log("Waiting for Kinect body before starting gameplay.");
        }

        return true;
    }
}
