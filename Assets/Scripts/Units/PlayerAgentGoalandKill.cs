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
    public List<Enemy> enemies;

    [SerializeField] public LayerMask goalLayer;

    public Gr_Grid grid;
    //private List<Unit> enemiesKilled; 

    private int initialEnemyCount;

    [SerializeField] GameObject[] goals;

    public int killCount; 
    public List<Unit> enemiesKilled;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //goals = FindObjectsByLayer(goalLayer);
   
        Application.runInBackground = true;
        player = FindAnyObjectByType<Player>();
        initialPosition = transform.position;
        grid = FindAnyObjectByType<Gr_Grid>();
        enemiesKilled = new List<Unit>();
        enemies = GetComponentsInChildren<Enemy>().ToList<Enemy>();
        Debug.Log("Enemy Count:" + enemies.Count);
        initialEnemyCount= enemies.Count;
    }

    // GameObject[] FindObjectsByLayer(LayerMask layerMask)
    // {
    //     GameObject[] allObjects = FindObjectsOfType<GameObject>();
    //     List<GameObject> objectsInLayer = new List<GameObject>();
        
    //     foreach (GameObject obj in allObjects)
    //     {
    //         if (layerMask == (layerMask | (1 << obj.layer)))
    //         {
    //             objectsInLayer.Add(obj);
    //         }
    //     }
        
    //     return objectsInLayer.ToArray();
    // }

    // Update is called once per frame
    public override void OnEpisodeBegin()
    {
        //goals = FindObjectsByLayer(goalLayer);
        Debug.Log($"=== EPISODE BEGIN ===");
        enemiesKilled.Clear();

        //Train in different situations
       // GameStateManager.instance.MoveToNextFloor();

        // foreach (GameObject go in goals)
        // {
        //     Debug.Log("Goal: " + go.transform.position);
        // }
        Debug.Log("Starting Training: " + runCount);
        runCount++;
        //goals = GetAllTilesFromLayer(targetTilemapLayer);

        //goal.gameObject.SetActive(true);
        //foreach(Goal goal in goals)
        //{
          //  goal.worldPosition = ;
        //}

        //Debug.Log("Start Training");
       // Debug.Log("Number of enemies in the initial episde: " + enemies.Count);
        //GameStateManager.instance.enemies = enemies;
        enemies = GameStateManager.instance.enemies; 
        player.health = 10;
        Debug.Log("Current Enemy count: " + enemies.Count);
        foreach(Enemy enemy in enemies)
        {
            Debug.Log("Enemy:" + enemy);
        }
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
                enemy.health = 2;
            }
            //Debug.Log("Current enemy hp: "+ enemy.health);
            enemy.gameObject.SetActive(true);
            //enemy.health = 1;
            //enemy.transform.position = enemy.currentPosition.worldPosition;
            //enemy.currentPosition.SetOccupant(enemy);
            //GameStateManager.instance.enemies.Add(enemy);
        }
        //transform.position = player.currentPosition.worldPosition;
        //player.Move(Vector2.zero);
        //transform.position = Vector2.zero;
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
        int action_chosen = actions.DiscreteActions[0];
        Debug.Log("Action chosen = " + action_chosen);

        switch(action_chosen)
        {
            // move up
            case 0:
                //AddReward(0.1f);
                HandleHitWall(new Vector2(transform.position.x, transform.position.y + 1)); 
                player.Move(new Vector2(transform.position.x, transform.position.y + 1));
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);  
                //GameStateManager.instance.ProcessAllEnemyActions();
                //AddReward(1f);
                //HandleNearDoor(player.currentPosition.worldPosition);
                //CheckOnGoal(player.currentPosition.worldPosition);
                //HandlePlayerDead(player.health);
                break;
            // move left
            case 1:
                //AddReward(0.1f);
                HandleHitWall(new Vector2(transform.position.x - 1, transform.position.y));
                player.Move(new Vector2(transform.position.x - 1, transform.position.y));
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);  
                //GameStateManager.instance.ProcessAllEnemyActions();
               // HandleNearDoor(player.currentPosition.worldPosition);
                //CheckOnGoal(player.currentPosition.worldPosition);
                //HandlePlayerDead(player.health);
                //AddReward(1f);
                break;
            // move down
            case 2:
                //AddReward(0.1f);
                HandleHitWall(new Vector2(transform.position.x, transform.position.y - 1));                
                player.Move(new Vector2(transform.position.x, transform.position.y - 1));
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);  
                //GameStateManager.instance.ProcessAllEnemyActions();
               // HandleNearDoor(player.currentPosition.worldPosition);
                //CheckOnGoal(player.currentPosition.worldPosition);
                //HandlePlayerDead(player.health);
                //AddReward(1f);
                break;
            // move right
            case 3:
                //AddReward(0.1f);
                HandleHitWall(new Vector2(transform.position.x + 1, transform.position.y));               
                player.Move(new Vector2(transform.position.x + 1, transform.position.y));
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);  
               // GameStateManager.instance.ProcessAllEnemyActions();
               // HandleNearDoor(player.currentPosition.worldPosition);
                //CheckOnGoal(player.currentPosition.worldPosition);
                //HandlePlayerDead(player.health);
                //AddReward(1f);
                break;
            // attack top - melee
            case 4:
                //AddReward(0.2f);
                E_Direction DirUp = E_Direction.Up;
                List<Gr_Tile> EffectRangeUp = player.attacks[0].getAreaOfEffect(DirUp,  player.currentPosition);
                HandleHitEnemy(EffectRangeUp);
                player.attacks[0].executeAttack(EffectRangeUp);
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);  
                //HandleKillAllEnemies();
                //GameStateManager.instance.ProcessAllEnemyActions();
                //HandleNearDoor(player.currentPosition.worldPosition);
                //HandleAllEnemiesKilled();
               // HandlePlayerDead(player.health);
                break;
            // attack bottom - melee
            case 5:
                //AddReward(0.2f);
                E_Direction DirDown = E_Direction.Down;
                List<Gr_Tile> EffectRangeDown = player.attacks[0].getAreaOfEffect(DirDown, player.currentPosition);
                HandleHitEnemy(EffectRangeDown);
                player.attacks[0].executeAttack(EffectRangeDown);
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);  
                //HandleKillAllEnemies();
                //GameStateManager.instance.ProcessAllEnemyActions();
               // HandleAllEnemiesKilled();
                //HandlePlayerDead(player.health);                
                break;
            // attack right - melee
            case 6:
                //AddReward(0.2f);
                E_Direction DirRight = E_Direction.Right;
                List<Gr_Tile> EffectRangeRight = player.attacks[0].getAreaOfEffect(DirRight, player.currentPosition);
                HandleHitEnemy(EffectRangeRight);
                player.attacks[0].executeAttack(EffectRangeRight);
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);  
                //HandleKillAllEnemies();
               // GameStateManager.instance.ProcessAllEnemyActions();
                //HandleAllEnemiesKilled();
                //HandlePlayerDead(player.health);                
                break;
            // attack left  - melee
            case 7:
                //AddReward(0.2f);
                E_Direction DirLeft = E_Direction.Left;
                List<Gr_Tile> EffectRangeLeft = player.attacks[0].getAreaOfEffect(DirLeft,  player.currentPosition);
                HandleHitEnemy(EffectRangeLeft);
                player.attacks[0].executeAttack(EffectRangeLeft);
                GameStateManager.instance.ProcessAllEnemyActions();
                HandlePlayerDead(player.health);  
                //HandleKillAllEnemies();
                //GameStateManager.instance.ProcessAllEnemyActions();
                //HandleAllEnemiesKilled();
                //HandlePlayerDead(player.health);    
                break;
        }
        //HandleKillEnemy();
        HandleAllEnemiesKilled();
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

     public void HandleKillEnemy()
     {
         //int enemyCount = 0;
         foreach(Enemy enemy in GameStateManager.instance.enemies)
         {
             //Debug.Log("Enemy check");
             //Debug.Log(GameStateManager.instance.enemies.Count);
             if (enemy.health<=0 || enemy.gameObject.activeSelf == false)
             {
                Debug.Log("Dead");
                 //AddReward(1f);
                 //killCount += 1;
               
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
            AddReward(100f);
            Debug.Log("Went to goal");
            Debug.Log("End Episode");
            EndEpisode();
    }

    public void HandleHitEnemy(List<Gr_Tile> effectRange)
    {
        //player.attacks[0].currentSelectedDirection = dir;
        bool hit = false;
        foreach(Gr_Tile box in effectRange)
        {
            if(box.occupant != null && box.walkable == true)
            {
                hit = true;
                Debug.Log("Occupant's HP:" + box.occupant.health);
                // for killing enemy
                if(box.occupant.health == 1)
                {
                    AddReward(1f);
                    //enemiesKilled.Add(box.occupant);
                    killCount += 1;
                    enemiesKilled.Add(box.occupant);
                    Debug.Log("Kill Count:" + killCount);
                    //box.occupant.gameObject.SetActive(false);
                }
                // if it is still alive after getting hit
                else
                {
                    AddReward(0.5f);
                }
                break;
            }
        }
        if(!hit)
        {
            AddReward(-1f);
        }
    }

    public void  HandleClosetoEnemy()
    {
        
    }

    public void HandleAllEnemiesKilled()
    {
        // Debug.Log("Enemies killed: " + killCount);
        // if(killCount>=10)
        // {
        //     //AddReward(1f);
        //     EndEpisode();
        // }
        int count = 0;
        foreach(Enemy enemy in GameStateManager.instance.enemies)
        {
            if(enemy.gameObject.activeSelf == false)
            {
                count += 1;
            }
        }
        if(count >= 10)
        {
            Debug.Log("All enemies are killed");
            EndEpisode();
        }
    }

    //  public void HandleNearDoor(Vector2 position)
    //  {
    //     foreach(GameObject goal in goals)
    //     {
    //     float distance = (position - (Vector2)goal.worldPosition).magnitude;
        
    //     if (distance < 0.5f) // Increased from 1 to 0.5 for more precise detection
    //     {
    //         Debug.Log($"REACHED GOAL at {goal.worldPosition}!");
    //         HandleGoToGoal();
    //         return;
    //     }
    //     else if (distance < 3f) // Increased from 5 to 3 for better proximity rewards
    //     {
    //         // Progressive rewards based on distance
    //         float proximityReward = (3f - distance) / 3f * 0.5f; // Max 0.5 reward when very close
    //         AddReward(proximityReward);
    //         Debug.Log($"Near goal! Distance: {distance}, Reward: {proximityReward}");
    //     }
    // }
    // }

    //  public void CheckOnGoal(Vector2 position)
    //  {
    //     foreach(GameObject goal in goals)
    //     {
    //         if(position == (Vector2)goal.transform.position)
    //         {
    //             HandleGoToGoal();
    //         }
    //     }
    //  }

      public void HandleHitWall(Vector2 direction)
      {
          if(!grid.IsTileWalkable(direction))
          {
              AddReward(-0.1f);
          }
          else
        {
            AddReward(0.05f);
        }
      }
}
