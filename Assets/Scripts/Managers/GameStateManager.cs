using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager instance { get; private set; }
    public Player player;
    [HideInInspector] public int floor = 1;
    public List<Enemy> enemies = new List<Enemy>();
    
    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(this);
        
        player = FindFirstObjectByType<Player>();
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
            if (e != null && e.gameObject.activeSelf && e.health > 0)
            {
                e.ProcessAction();
            } 
        }
    }

    public void MoveToNextFloor()
    {
        StartCoroutine(NextFloorRoutine());
    }
    
    private IEnumerator NextFloorRoutine()
    {
        floor++;
        player.isMoving = true;
        
        // fade out
        UIManager.instance.TogglePanel(true);

        // wait for fade duration
        yield return new WaitForSeconds(UIManager.instance.fadeDuration);

        // generate next floor
        Gr_Grid.instance.GenerateRooms();
        Gr_Grid.instance.CreateGrid();

        // move player
        player.ImmediatelyMove(Gr_Grid.instance.spawnInfo.spawn);

        // update UI
        UIManager.instance.SetFloorText(floor);

        // fade in
        UIManager.instance.TogglePanel(false);
        player.isMoving = false;
    }
    
    public void RefreshEnemiesList()
    {
        enemies.Clear();
        GetAllEnemies();
    }
}