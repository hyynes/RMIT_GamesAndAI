using UnityEngine;

public class meleeAttack : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        
    }

    public static Vector2 meleeRange(GridTile currentPosition)
    {
        return new Vector2(currentPosition.gridX, currentPosition.gridY+1);
    }
}
