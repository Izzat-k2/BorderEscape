using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackController : MonoBehaviour {
    //track prefabs
    public GameObject[] tracks;
    //initial speed
    public float initialSpeed;
    //accelerate rate per acceleratedNumber
    public float speedRate;
    //the number of completed tracks before accelerating
    public int acceleratedNumber;
    //track length
    public float length;


    //completed track
    [HideInInspector]
    public int count;
    //current speed
    [HideInInspector]
    public float currentSpeed;

    //runtime multiplier applied on top of currentSpeed so we can tweak run speed in-game
    private float runtimeSpeedMultiplier = 1f;

    private void Awake() {
        count = 0;

        if(DataTransformer.initialSpeed <= 0f) {
            currentSpeed = Mathf.Max(0f, initialSpeed);

            DataTransformer.initialSpeed = currentSpeed;
            DataTransformer.currentSpeed = currentSpeed;
        } else {
            currentSpeed = DataTransformer.initialSpeed;
        }
    }

	
	//complete one track
    public void RunOver() {
        count++;

        if (count % acceleratedNumber == 0) {
            currentSpeed = currentSpeed * speedRate;

            DataTransformer.currentSpeed = currentSpeed;
        }
    }

	//on pause button clicked
    public void Stop() {
        currentSpeed = 0;
    }

	//on continue button clicked
    public void Continue() {
        currentSpeed = DataTransformer.currentSpeed;
    }

    //set multiplier from runtime UI/debug controls
    public void SetRuntimeSpeedMultiplier(float multiplier)
    {
        runtimeSpeedMultiplier = Mathf.Clamp(multiplier, 0.1f, 5f);
    }

    //actual displacement per frame considers both base speed and multiplier
    public float GetEffectiveSpeedPerSecond()
    {
        return currentSpeed * runtimeSpeedMultiplier;
    }
}
