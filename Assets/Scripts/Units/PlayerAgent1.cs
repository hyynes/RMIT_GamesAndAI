using System;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;
using Unity.VisualScripting;
using UnityEngine.InputSystem;

public class PlayerAgent1 : Agent
{
    private int runCount = 1;
    int i = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.runInBackground = true;
    }

    // Update is called once per frame
    public override void OnEpisodeBegin()
    {
        Debug.Log("Starting Training: " + runCount);
        runCount++;
        
    }

    private void FixedUpdate()
    {
        AddReward(1f);
        
        i++;
        if (i > 5)
        {
            GoEndEpisode();
        }

        
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(1.0f);
    }

    private void GoEndEpisode()
    {
        EndEpisode();
    }
}
