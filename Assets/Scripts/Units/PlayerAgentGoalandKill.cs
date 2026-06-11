using System;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Runtime.InteropServices;
public class PlayerAgentGoalandKill : Agent
{
    public float speedMultiplier;

    public Player player;
    private int runCount = 1;
    Vector3 initialPosition;

    //public List<Enemy> initialenemies;
    public GameObject root;
    public List<Enemy> enemies;
    public Gr_Grid grid;
    private List<Unit> enemiesKilled; 

    private int initialEnemyCount;

    public Goal goal;
    

    //int i = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.runInBackground = true;
        player = FindAnyObjectByType<Player>();
        initialPosition = transform.position;
        grid = FindAnyObjectByType<Gr_Grid>();
        enemiesKilled = new List<Unit>();
        Debug.Log("Enemy Count:" + enemies.Count);
        initialEnemyCount= enemies.Count;
    }

    // Update is called once per frame
    public override void OnEpisodeBegin()
    {
        Debug.Log($"=== EPISODE BEGIN ===");
        Debug.Log("Starting Training: " + runCount);
        runCount++;
        // goal.gameObject.SetActive(true);
        
        //Debug.Log("Start Training");
       // Debug.Log("Number of enemies in the initial episde: " + enemies.Count);
        //GameStateManager.instance.enemies = enemies;
        foreach(Enemy enemy in enemies)
        {
            if(enemy is Ogre ogre)
            {
                enemy.health = 3;
            }
            if(enemy is Barbarian barbarian)
            {
                enemy.health = 2;
            }
            if(enemy is Wizard wizard)
            {
                enemy.health = 1;
            }
            //Debug.Log("Current enemy hp: "+ enemy.health);
            enemy.gameObject.SetActive(true);
            //enemy.health = 1;
            enemy.transform.position = enemy.currentPosition.worldPosition;
            enemy.currentPosition.SetOccupant(enemy);
            //GameStateManager.instance.enemies.Add(enemy);
        }
        //transform.position = player.currentPosition.worldPosition;
        player.Move(initialPosition);
    }

    //public void Update()
    //{
      //  HandleKillAllEnemies();
    //}

    //public override void CollectObservations(VectorSensor sensor)
    // {
    //     // Debug.Log("activated finding observations");
    //     // //sensor.AddObservation(1.0f);
    //      foreach(Enemy enemy in enemies)
    //      {
    //      if(enemy.enabled)
    //      {
    //          //sensor.AddObservation(enemy.currentPosition.gridX);
    //         //sensor.AddObservation(enemy.currentPosition.gridY);
    //         Vector2 relativePosition = enemy.transform.position - transform.position;
    //         sensor.AddObservation(enemy.transform.position.x);
    //         //sensor.AddObservation(enemy.transform.position.y);
    //          sensor.AddObservation(relativePosition.x);
    //          sensor.AddObservation(relativePosition.y);
    //      }
    //      else
    //      {
    //          sensor.AddObservation(-1.0f);
    //          sensor.AddObservation(-1.0f);
    //      }
    //      }
    //}

    public override void OnActionReceived(ActionBuffers actions)
    {
        //Debug.Log("Gamestatemanager enemies count:" + GameStateManager.instance.enemies.Count);
        //Debug.Log("Activate Decision");
        int action_chosen = actions.DiscreteActions[0];
        Debug.Log("Action chosen = " + action_chosen);

        switch(action_chosen)
        {
            // // Do Nothing
            // case 0:
            //     AddReward(-1f);
            //     Debug.Log("Do Nothing");
            //     //GameStateManager.instance.ProcessAllEnemyActions();
            //     HandlePlayerDead(player.health);
            //     break;
            // move up
            case 0:
                //HandleHitWall(new Vector2(transform.position.x, transform.position.y + 1));
                player.Move(new Vector2(transform.position.x, transform.position.y + 1));
                //GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);
                break;
            // move right
            case 1:
                //HandleHitWall(new Vector2(transform.position.x - 1, transform.position.y));
                player.Move(new Vector2(transform.position.x - 1, transform.position.y));
                //GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);
                break;
            // move down
            case 2:
                //HandleHitWall(new Vector2(transform.position.x, transform.position.y - 1));
                player.Move(new Vector2(transform.position.x, transform.position.y - 1));
                //GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);
                break;
            case 3:
                //HandleHitWall(new Vector2(transform.position.x + 1, transform.position.y));
                player.Move(new Vector2(transform.position.x + 1, transform.position.y));
               // GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);
                break;
            // attack top - melee
            case 4:
                //AddReward(1f);
                E_Direction DirUp = E_Direction.Up;
                List<Gr_Tile> EffectRangeUp = player.attacks[0].getAreaOfEffect(DirUp,  player.currentPosition);
                HandleHitEnemy(EffectRangeUp);
                player.attacks[0].executeAttack(EffectRangeUp);
                HandleKillAllEnemies();
                //GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);
                break;
            // attack bottom - melee
            case 5:
                //AddReward(1f);
                E_Direction DirDown = E_Direction.Down;
                List<Gr_Tile> EffectRangeDown = player.attacks[0].getAreaOfEffect(DirDown, player.currentPosition);
                HandleHitEnemy(EffectRangeDown);
                player.attacks[0].executeAttack(EffectRangeDown);
                HandleKillAllEnemies();
                //GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);                
                break;
            // attack right - melee
            case 6:
                //AddReward(1f);
                E_Direction DirRight = E_Direction.Right;
                List<Gr_Tile> EffectRangeRight = player.attacks[0].getAreaOfEffect(DirRight, player.currentPosition);
                HandleHitEnemy(EffectRangeRight);
                player.attacks[0].executeAttack(EffectRangeRight);
                HandleKillAllEnemies();
               // GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);                
                break;
            // attack left  - melee
            case 7:
                //AddReward(1f);
                E_Direction DirLeft = E_Direction.Left;
                List<Gr_Tile> EffectRangeLeft = player.attacks[0].getAreaOfEffect(DirLeft,  player.currentPosition);
                HandleHitEnemy(EffectRangeLeft);
                player.attacks[0].executeAttack(EffectRangeLeft);
                HandleKillAllEnemies();
                //GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);    
                break;
        }
    }

    public void HandlePlayerDead(int health)
    {
        // if it dies 
        if(health <=0)
        {
            AddReward(-1f);
            EndEpisode();
        }
    }

    public void HandleKillAllEnemies()
    {
        AddReward(1f);
        int enemyCount = 0;
        foreach(Enemy enemy in GameStateManager.instance.enemies)
        {
            //Debug.Log("Enemy check");
            //Debug.Log(GameStateManager.instance.enemies.Count);
            if (enemy.health<=0)
            {
                AddReward(2f);
                enemyCount += 1;
                //Debug.Log(runCount + " enemyCount = " + enemyCount);
                 //if (enemyCount >= enemies.Count)
                 //{
                    //  //Debug.Log("No enemies left");
                    //  //Debug.Log("End episode");
                    //  AddReward(1f);
                    //  enemiesKilled.Clear();
                    //  //GameStateManager.instance.enemies = enemies;
                    //  enemyCount = 0;
                    //  EndEpisode();
                    //goal.gameObject.SetActive(true);
                 //}
                //Debug.Log("Continue process");
            }
        }
        //  if(GameStateManager.instance.enemies.Count <= 0)
        //  {
        //      //Debug.Log("No enemies left");
        //      //Debug.Log("End episode");
        //      //AddReward(1f);
        //      //enemiesKilled.Clear();
        //      //GameStateManager.instance.enemies = enemies;
        //      EndEpisode();
        //  }
    }

    public void HandleGoToGoal()
    {
        /*if(goal.gameObject.activeSelf == false)
        {
            AddReward(-1f);
        }
        else
        {
            AddReward(1f);
            Debug.Log("Went to goal");
            Debug.Log("End Episode");
            EndEpisode();
        }*/
    }

    public void HandleHitEnemy(List<Gr_Tile> effectRange)
    {
        //player.attacks[0].currentSelectedDirection = dir;
        int noOccupantorUnwalkable = 0;
        foreach(Gr_Tile box in effectRange)
        {
            if(box.occupant != null && box.walkable == true)
            {
                if(box.occupant.health == 1)
                {
                    AddReward(1f);
                    enemiesKilled.Add(box.occupant);
                }
                AddReward(1f);
                break;
            }
            else if (box.walkable == false)
            {
                noOccupantorUnwalkable += 1;
            }
            else if(box.walkable == true && box.occupant == null)
            {
                noOccupantorUnwalkable += 1;
            }
        }
        if(noOccupantorUnwalkable >= effectRange.Count)
        {
            AddReward(-1f);
        }
    }

    //  public void HandleHitWall(Vector2 direction)
    //  {
    //      if(!grid.IsTileWalkable(direction))
    //      {
    //          AddReward(-1f);
    //      }
    //  }
}
