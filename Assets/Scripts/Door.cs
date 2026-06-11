using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Door : MonoBehaviour
{
    
    public Gr_Tile currentPosition;

    public Tilemap doorTilemap;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(transform.position);
        currentPosition = Gr_Grid.instance.NodeFromWorldPoint(transform.position); 
        Debug.Log("Door Position:" + currentPosition.worldPosition);
        currentPosition.walkable = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(GameStateManager.instance.enemies.Count <= 0 )
        {
            this.gameObject.SetActive(false);
            currentPosition.walkable = true;
        }
    }
}
