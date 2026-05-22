using UnityEngine;

// generic enemy class, extend any enemies from this general method
public class Enemy : Unit
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitialisePosition();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void ProcessAction()
    {
        Vector2 movement = new Vector2(transform.position.x, transform.position.y - 1);
        if (grid.IsTileWalkable(movement))
            Move(movement);
    }
}
