using System;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerAgent1 : Agent
{
    public float speedMultiplier;

    public Player player;
    public GameStateManager gsm;
    private int runCount = 1;
    //Vector3 initialPosition;
    int i = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.runInBackground = true;
        player = FindAnyObjectByType<Player>();
        gsm = FindAnyObjectByType<GameStateManager>();
        //initialPosition = player.currentPosition.worldPosition;
    }

    // Update is called once per frame
    public override void OnEpisodeBegin()
    {/*
        Debug.Log("Starting Training: " + runCount);
        runCount++;*/
        Debug.Log("Start Training");
        foreach(Enemy enemy in gsm.enemies)
        {
            enemy.gameObject.SetActive(true);
            enemy.transform.position = enemy.currentPosition.worldPosition;
        }
        transform.position = player.currentPosition.worldPosition;
        
    }
    
    private void FixedUpdate()
    {
        //AddReward(1f);
        /*
        i++;
        if (i > 5)
        {
            GoEndEpisode();
        }*/

        if(gsm.enemies.Count == 0)
        {
            HandleKillEnemy();
        }
        
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        Debug.Log("activated finding observations");
        //sensor.AddObservation(1.0f);
        foreach(Enemy enemy in gsm.enemies)
        {
            if(enemy.enabled)
            sensor.AddObservation(enemy.currentPosition.gridX);
            sensor.AddObservation(enemy.currentPosition.gridY);
        }
    }

    private void GoEndEpisode()
    {
        EndEpisode();
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        Debug.Log("Activate Decision");
        int action_chosen = actions.DiscreteActions[0];
        Debug.Log("Action chosen = " + action_chosen);

        switch(action_chosen)
        {
            // Do Nothing
            case 0:
                AddReward(1f);
                Debug.Log("Do Nothing");
                //gsm.ProcessAllEnemyActions();
                break;
            // move up
            case 1:
                AddReward(1f);
                player.Move(new Vector2(transform.position.x, transform.position.y + 1));
                gsm.ProcessAllEnemyActions();
                break;
            // move right
            case 2:
                AddReward(1f);
                player.Move(new Vector2(transform.position.x - 1, transform.position.y));
                gsm.ProcessAllEnemyActions();
                break;
            // move down
            case 3:
                AddReward(1f);
                player.Move(new Vector2(transform.position.x, transform.position.y - 1));
                gsm.ProcessAllEnemyActions();
                break;
            case 4:
                AddReward(1f);
                player.Move(new Vector2(transform.position.x + 1, transform.position.y));
                gsm.ProcessAllEnemyActions();
                break;
            // attack top - melee
            case 5:
                E_Direction DirUp = E_Direction.Up;
                List<Gr_Tile> EffectRangeUp = player.attacks[0].getAreaOfEffect(DirUp, player.grGrid, player.currentPosition);
                player.attacks[0].executeAttack(EffectRangeUp);
                gsm.ProcessAllEnemyActions();
                break;
            // attack bottom - melee
            case 6:
                E_Direction DirDown = E_Direction.Down;
                List<Gr_Tile> EffectRangeDown = player.attacks[0].getAreaOfEffect(DirDown, player.grGrid, player.currentPosition);
                player.attacks[0].executeAttack(EffectRangeDown);
                gsm.ProcessAllEnemyActions();
                break;
            // attack right - melee
            case 7:
                E_Direction DirRight = E_Direction.Right;
                List<Gr_Tile> EffectRangeRight = player.attacks[0].getAreaOfEffect(DirRight, player.grGrid, player.currentPosition);
                player.attacks[0].executeAttack(EffectRangeRight);
                gsm.ProcessAllEnemyActions();
                break;
            // attack left  - melee
            case 8:
                E_Direction DirLeft = E_Direction.Left;
                List<Gr_Tile> EffectRangeLeft = player.attacks[0].getAreaOfEffect(DirLeft, player.grGrid, player.currentPosition);
                player.attacks[0].executeAttack(EffectRangeLeft);
                gsm.ProcessAllEnemyActions();
                break;
        //gsm.ProcessAllEnemyActions();
        }
    }

    public void HandleKillEnemy()
    {
        AddReward(1f);
        if(gsm.enemies.Count <= 0 )
        {
            Debug.Log("End episode: all enemies are killed");
            EndEpisode();
        }
    }

    public void HandleDownPlayer()
    {
        AddReward(-1f);
        if(player.health <= 0 )
        {
            Debug.Log("End episode: because hero is dead.");
            EndEpisode();
        }
    }

    public void HandleArriveDoor()
    {
        
    }
}

