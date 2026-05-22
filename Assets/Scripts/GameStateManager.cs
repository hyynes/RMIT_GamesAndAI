using System.Collections.Generic;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager instance { get; private set; }

    public Enemy[] enemies;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
            instance = this;
        
        GetAllEnemies();
    }

    void GetAllEnemies()
    {
        enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
    }

    public void ProcessAllEnemyActions()
    {
        foreach (Enemy e in enemies)
        {
            e.ProcessAction();
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
