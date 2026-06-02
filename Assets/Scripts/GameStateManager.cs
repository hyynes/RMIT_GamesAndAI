using System.Collections.Generic;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager instance { get; private set; }

    public List<Enemy> enemies = new List<Enemy>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
            instance = this;
        
        GetAllEnemies();
    }

    void GetAllEnemies()
    {
        enemies.AddRange(FindObjectsByType<Enemy>(FindObjectsSortMode.None));
    }

    public void RemoveEnemy(Enemy enemy)
    {
        enemies.Remove(enemy);
        if(enemies.Count <= 0)
        {
            Debug.Log("No enemies remain. Door is open");
        }
        else
        {
            Debug.Log("Enemies remaining: " + enemies.Count);
        }
    }

    public void ProcessAllEnemyActions()
    {
        foreach (Enemy e in enemies)
        {
            e.ProcessAction();
        }
    }
}