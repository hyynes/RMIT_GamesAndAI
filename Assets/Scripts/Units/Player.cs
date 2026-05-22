using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Unit
{
    public GameObject sword;
    bool hasDoneSomething = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitialisePosition();
    }
    
    // Update is called once per frame
    void Update()
    {
        ProcessAction();
    }

    public override void ProcessAction()
    {
        hasDoneSomething = ProcessMovement() || Attack();

        if (hasDoneSomething)
        {
            GameStateManager.instance.ProcessAllEnemyActions();
        }
    }

    public bool ProcessMovement()
    {
        Vector2? movement = null;
        
        if (Input.GetKeyDown("w"))
        {
            movement = new Vector2(transform.position.x, transform.position.y + 1);
        }
        else if (Input.GetKeyDown("a"))
        {
            movement = new Vector2(transform.position.x - 1, transform.position.y);
        }
        else if (Input.GetKeyDown("s"))
        {
            movement = new Vector2(transform.position.x, transform.position.y - 1);
        }
        else if (Input.GetKeyDown("d"))
        {
            movement = new Vector2(transform.position.x + 1, transform.position.y);
        }

        if (movement.HasValue && grid.IsTileWalkable(movement.Value))
        {
            Move(movement.Value);
            return true;
        }

        return false;
    }
    
    public bool Attack()
    {
        if(Input.GetKeyDown("1"))
        {
            MeleeAttack mA = new MeleeAttack();
            mA.meleeRange(currentPosition, transform);
            return true;
        }

        return false;
    }
}
