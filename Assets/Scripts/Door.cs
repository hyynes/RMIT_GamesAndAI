using UnityEngine;
using UnityEngine.Tilemaps;

public class Door : MonoBehaviour
{
    public Gr_Grid grGrid;
    public Gr_Tile currentPosition;

    public Tilemap doorTilemap;
    public GameStateManager gsm;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(transform.position);
        currentPosition = grGrid.NodeFromWorldPoint(transform.position); 
        Debug.Log("Door Position:" + currentPosition.worldPosition);
        currentPosition.walkable = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(gsm.enemies.Count <= 0 )
        {
            this.gameObject.SetActive(false);
            currentPosition.walkable = true;
        }
    }
}
