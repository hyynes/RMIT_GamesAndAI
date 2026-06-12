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
using System.Transactions;
using UnityEngine.Tilemaps;
using Random = System.Random;

public class PlayerAgent2 : Agent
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
    private List<Vector2> enemyInitialPositionList;

    private int initialEnemyCount;

    public Gr_Tile goal;
    
    public Tilemap groundTilemap;

    private Vector2 distPlayerToGoal = Vector2.zero; 
    private float shortestDistanceToGoal = 999999999f; 
    

    //int i = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.runInBackground = true;
        player = FindAnyObjectByType<Player>();
        // initialPosition = transform.position;
        // enemiesKilled = new List<Unit>();
        // Debug.Log("Enemy Count:" + enemies.Count);
        // enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None).ToList();
        // initialEnemyCount= enemies.Count;
        // enemyInitialPositionList = new List<Vector2>();
        // foreach (Enemy enemy in enemies)
        // {
        //     enemyInitialPositionList.Add(enemy.transform.position);
        // }
        
        // int randomInt = UnityEngine.Random.Range(0, 1);
        // if (randomInt == 0)
        // {
        //     Vector2Int doorLocation = new Vector2Int(10, 15);
        //     
        //     // Vector2Int doorLocation = new Vector2Int(0, 0);
        //     Vector3Int goalCell = new Vector3Int(10, 15, 0);
        //     Vector2 goalWorldPos = groundTilemap.GetCellCenterWorld(goalCell);
        //     Gr_Grid.instance.grid[doorLocation.x, doorLocation.y] = new Goal(goalWorldPos);
        //     Debug.Log(Gr_Grid.instance);
        //     
        //     Debug.Log("Goal Northside" + Gr_Grid.instance.grid[doorLocation.x, doorLocation.y]);
        //     grid.PaintDoorTile(doorLocation);
        // }
        // else
        // {
        //     // Vector2Int doorLocation2 = new Vector2Int(-12, -15);
        //     Vector2Int doorLocation2 = new Vector2Int(-12, -15);
        //     Vector3Int goalCell = new Vector3Int(-12, -15, 0);
        //     Vector2 goalWorldPos = groundTilemap.GetCellCenterWorld(goalCell);
        //     Gr_Grid.instance.grid[doorLocation2.x, doorLocation2.y] = new Goal(goalWorldPos);
        //     Debug.Log(Gr_Grid.instance);
        //     
        //     Debug.Log("Goal Southside" + Gr_Grid.instance.grid[doorLocation2.x, doorLocation2.y]);
        //     grid.PaintDoorTile(doorLocation2);
        // }
    }

    public override void OnEpisodeBegin()
    {
        Debug.Log("Starting Training: " + runCount);
        runCount++;
        
        // Reset player
        player.health = 100;
        
        GameStateManager.instance.MoveToNextFloor();
        shortestDistanceToGoal = 999999999f;

        // player.Move(initialPosition);

        // Reset enemies to initial positions
        // for (int i = 0; i < enemies.Count && i < enemyInitialPositionList.Count; i++)
        // {
        //     if (enemies[i] != null)
        //     {
        //         enemies[i].gameObject.SetActive(true);
        //         enemies[i].Move(enemyInitialPositionList[i]);
        //         enemies[i].health = GetEnemyMaxHealth(enemies[i]);
        //     }
        // }
    }

    // private int GetEnemyMaxHealth(Enemy enemy)
    // {
    //     if (enemy is Ogre) return 3;
    //     if (enemy is Barbarian) return 2;
    //     if (enemy is Wizard) return 1;
    //     return 1;
    // }

    public override void CollectObservations(VectorSensor sensor)
     {
         // // Debug.Log("activated finding observations");
         // // //sensor.AddObservation(1.0f);
         //  foreach(Enemy enemy in enemies)
         //  {
         //      if(enemy.enabled)
         //      { 
         //          //sensor.AddObservation(enemy.currentPosition.gridX);
         //          ////sensor.AddObservation(enemy.currentPosition.gridY);
         //          Vector2 relativePosition = enemy.transform.position - transform.position;
         //          //sensor.AddObservation(enemy.transform.position.x);
         //          //sensor.AddObservation(enemy.transform.position.y);
         //          sensor.AddObservation(relativePosition.x);
         //          sensor.AddObservation(relativePosition.y);
         //      }
         //      else
         //      {
         //          sensor.AddObservation(-1.0f); 
         //          sensor.AddObservation(-1.0f);
         //      }
         //  }
         //  
         //  if (goal != null)
         //  {
         //      Vector2 relativePosition = goal.worldPosition - (Vector2)transform.position;
         //      sensor.AddObservation(relativePosition.x);
         //      sensor.AddObservation(relativePosition.y);
         //  }
         //  else
         //  {
         //      sensor.AddObservation(-1.0f); 
         //      sensor.AddObservation(-1.0f);
         //  }
     }

    public override void OnActionReceived(ActionBuffers actions)
    {
        //Debug.Log("Gamestatemanager enemies count:" + GameStateManager.instance.enemies.Count);
        //Debug.Log("Activate Decision");
        // Small Penalty for taking actions
        if (GameStateManager.instance == null)
        {
            Debug.LogError("GameStateManager.instance is null!");
            return;
        }
        
        AddReward(-0.001f);
        int action_chosen = actions.DiscreteActions[0];
        // Debug.Log("Action chosen = " + action_chosen);

        switch(action_chosen)
        {
            case 0:
                Vector2 newPos = new Vector2(transform.position.x, transform.position.y + 1);
                if (!HandleHitWall(newPos))
                {
                    player.Move(newPos);
                }
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);
                break;
            // move left
            case 1:
                Vector2 newPos2 = new Vector2(transform.position.x - 1, transform.position.y);
                if (!HandleHitWall(newPos2))
                {
                    player.Move(newPos2);
                }
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);
                break;
            // move down
            case 2:
                Vector2 newPos3 =new Vector2(transform.position.x, transform.position.y - 1);
                if (!HandleHitWall(newPos3))
                {
                    player.Move(newPos3);
                }
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);
                break;
            // move right
            case 3:
                Vector2 newPos4 = new Vector2(transform.position.x + 1, transform.position.y);
                if (!HandleHitWall(newPos4))
                {
                    player.Move(newPos4);
                }
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);
                break;
            // attack top - melee
            case 4:
                E_Direction DirUp = E_Direction.Up;
                List<Gr_Tile> EffectRangeUp = player.attacks[0].getAreaOfEffect(DirUp,  player.currentPosition);
                HandleHitEnemy(EffectRangeUp);
                player.attacks[0].executeAttack(EffectRangeUp);
                // HandleKillAllEnemies();
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);
                break;
            // attack bottom - melee
            case 5:
                E_Direction DirDown = E_Direction.Down;
                List<Gr_Tile> EffectRangeDown = player.attacks[0].getAreaOfEffect(DirDown, player.currentPosition);
                HandleHitEnemy(EffectRangeDown);
                player.attacks[0].executeAttack(EffectRangeDown);
                // HandleKillAllEnemies();
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);                
                break;
            // attack right - melee
            case 6:
                E_Direction DirRight = E_Direction.Right;
                List<Gr_Tile> EffectRangeRight = player.attacks[0].getAreaOfEffect(DirRight, player.currentPosition);
                HandleHitEnemy(EffectRangeRight);
                player.attacks[0].executeAttack(EffectRangeRight);
                // HandleKillAllEnemies();
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);                
                break;
            // attack left  - melee
            case 7:
                E_Direction DirLeft = E_Direction.Left;
                List<Gr_Tile> EffectRangeLeft = player.attacks[0].getAreaOfEffect(DirLeft,  player.currentPosition);
                HandleHitEnemy(EffectRangeLeft);
                player.attacks[0].executeAttack(EffectRangeLeft);
                // HandleKillAllEnemies();
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);    
                break;
        }
    }

    public void HandlePlayerDead(int health)
    {
        // if it dies 
        if(health <=0)
        {
            AddReward(-100f);
            EndEpisode();
        }
    }

    public void HandleGoToGoal()
    {
        // This is the active goal that the player reached
        Debug.Log("Rewarded for reaching goal");
        AddReward(1000f);
        EndEpisode();
    }

    public void HandleHitEnemy(List<Gr_Tile> effectRange)
    {
        bool bEnemyHit = false;
        foreach(Gr_Tile box in effectRange)
        {
            if(box.occupant != null)
            {
                bEnemyHit = true;
                //Debug.Log("Rewarded for hitting the enemy");
                AddReward(1f);
                if(box.occupant.health == 1)
                {
                    AddReward(4f);
                    // enemiesKilled.Add(box.occupant);
                }
            }
        }
        if(!bEnemyHit)
        {
            //Debug.Log("Punished for attacking nothing.");
            AddReward(-1f);
        }
    }

    private bool HandleHitWall(Vector2 direction)
    {
        if(!grid.IsTileWalkable(direction))
        {
            //Debug.Log("Punished for walking into the wall");
            AddReward(-0.1f);
            return true; // Hit wall
        }
        return false; // Valid move
    }
}
