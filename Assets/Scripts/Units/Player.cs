using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Unit
{
    public bool isInAttack;

    public GameObject sword;
    private bool hasDoneSomething = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isInAttack = false;
        InitialisePosition();
    }
    
    // Update is called once per frame
    void Update()
    {
        AttemptSelectAttack();
        ProcessAction();
    }

    public override void ProcessAction()
    {
        hasDoneSomething = ProcessMovement() || ProcessAttack();

        if (hasDoneSomething)
        {
            GameStateManager.instance.ProcessAllEnemyActions();
        }
    }

    public bool ProcessAttack()
    {
        if (!isInAttack)
            return false;

        List<GridTile> effectRange = null;
        
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            effectRange = selectedAttack.getAreaOfEffect(E_Direction.Up, grid, currentPosition);
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            effectRange = selectedAttack.getAreaOfEffect(E_Direction.Down, grid, currentPosition);
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            effectRange = selectedAttack.getAreaOfEffect(E_Direction.Left, grid, currentPosition);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            effectRange = selectedAttack.getAreaOfEffect(E_Direction.Right, grid, currentPosition);
        }

        if (effectRange != null)
        {
            Debug.Log("b");
            selectedAttack.executeAttack(effectRange);
            selectedAttack = null;
            isInAttack = false;
            return true;
        }
        
        return false;
    }
    
    private void AttemptSelectAttack()
    {
        // this is not good method invocation, should probably add a cancel selection in this if statement
        if (isInAttack)
            return;
        
        // attacks[0] should be melee attack, attacks[1] should be ranged attack, etc.
        if(Input.GetKeyDown("1"))
        {
            selectedAttack = attacks[0];
        }
        else if(Input.GetKeyDown("2"))
        {
            selectedAttack = attacks[1];
        }

        if (selectedAttack != null)
        {
            // idk what this does - danny
            isInAttack = true;
            selectedAttack.showAttackRange(currentPosition, grid);   
        }
    }

    public bool ProcessMovement()
    {
        if (isInAttack)
            return false;
        
        Vector2? movement = null;
        
        if (Input.GetKeyDown(KeyCode.W))
        {
            movement = new Vector2(transform.position.x, transform.position.y + 1);
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            movement = new Vector2(transform.position.x - 1, transform.position.y);
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            movement = new Vector2(transform.position.x, transform.position.y - 1);
        }
        else if (Input.GetKeyDown(KeyCode.D))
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
}
