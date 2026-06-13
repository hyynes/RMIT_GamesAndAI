using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class Player : Unit
{
    bool hasDoneSomething = false;
    public List<Attack> attacks;
    
    private Attack selectedAttack = null;
    
    // this is bad implementation imo
    private KeyCode? selectedAttackKeyCode = null;
    
    public PlayerAgent2 playerAgent;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = 10;
        ImmediatelyMove(Gr_Grid.instance.spawnInfo.spawn);
        InitialisePosition();
        UIManager.instance.UpdateHealth(health);
    }
    
    // Update is called once per frame
    void Update()
    {
        if (isMoving)
            return;
        
        ProcessAction();
    }

    private void SelectAttackDirection()
    {
        if (selectedAttack == null)
            return;
        
        if (Input.GetKeyDown(KeyCode.W))
        {
            selectedAttack.UpdateSelectedDirection(E_Direction.Up, currentPosition);
        }
        
        if (Input.GetKeyDown(KeyCode.A))
        {
            selectedAttack.UpdateSelectedDirection(E_Direction.Left, currentPosition);
        }
        
        if (Input.GetKeyDown(KeyCode.S))
        {
            selectedAttack.UpdateSelectedDirection(E_Direction.Down, currentPosition);
        }
        
        if (Input.GetKeyDown(KeyCode.D))
        {
            selectedAttack.UpdateSelectedDirection(E_Direction.Right, currentPosition);
        }
    }

    private void AttemptSelectAttack()
    {
        if (selectedAttack != null)
            return;
        
        // select attack accordingly
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            selectedAttack = attacks[0];
            selectedAttackKeyCode = KeyCode.Alpha1;
        }
        else if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            selectedAttack = attacks[1];
            selectedAttackKeyCode = KeyCode.Alpha2;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            selectedAttack = attacks[2];
            selectedAttackKeyCode = KeyCode.Alpha3;
        }

        if (selectedAttack != null)
        {
            selectedAttack.ShowAttackRange(); 
            selectedAttack.UpdateSelectedDirection(E_Direction.Up, currentPosition);
            UIManager.instance.ToggleControlsUI();
        }
    }
    public override void ProcessAction()
    {
        bool bAttackedThisTurn = false;
        
        if (selectedAttack == null)
        {
            AttemptSelectAttack();
        }
        else
        {
            bAttackedThisTurn = ProcessAttack();
        }
        
        SelectAttackDirection();
        hasDoneSomething = ProcessMovement() || bAttackedThisTurn;
        
        if (hasDoneSomething)
        {
            GameStateManager.instance.ProcessAllEnemyActions();
        }
    }

    private bool ProcessAttack()
    {
        if (selectedAttack == null)
            return false;

        // if we're cancelling an attack
        if (Input.GetKeyDown(KeyCode.X))
        {
            CancelAttack();
            return false;
        }

        // if we're confirming an attack
        if (Input.GetKeyDown(selectedAttackKeyCode.Value))
        {
            // Get the effect range for the selected direction
            List<Gr_Tile> effectRange = selectedAttack.getAreaOfEffect(selectedAttack.currentSelectedDirection, currentPosition);
            
            // Execute the attack
            selectedAttack.executeAttack(effectRange);
            CancelAttack();
            return true;
        }

        return false;
    }

    private void CancelAttack()
    {
        selectedAttack.StopDrawing();
        UIManager.instance.ToggleControlsUI();
        selectedAttack = null;
        selectedAttackKeyCode = null;
    }

    public bool ProcessMovement()
    {
        if (selectedAttack != null)
            return false;
        
        // for moving the player
        Vector2? movement = null;
        if (Input.GetKeyDown(KeyCode.W))
        {
            movement = new Vector2(transform.position.x, transform.position.y + 1);
        }
        
        if (Input.GetKeyDown(KeyCode.A))
        {
            movement = new Vector2(transform.position.x - 1, transform.position.y);
            isFacingRight = false;
        }
        
        if (Input.GetKeyDown(KeyCode.S))
        {
            movement = new Vector2(transform.position.x, transform.position.y - 1);
        }
        
        if (Input.GetKeyDown(KeyCode.D))
        {
            movement = new Vector2(transform.position.x + 1, transform.position.y);
            isFacingRight = true;
        }

        if (movement.HasValue && Gr_Grid.instance.IsTileWalkable(movement.Value))
        {
            Move(movement.Value);
            Flip();
            return true;
        }

        return false;
    }

    public override void TakeDamage()
    {
        health -=1;
        UIManager.instance.UpdateHealth(health);
        
        if (playerAgent != null)
        {
            playerAgent.AddReward(-0.5f); // Punish for taking damage
            // Debug.Log("Punished for taking damage");
        }
        
        if (health <= 0)
        {
            GameStateManager.instance.HandleGameOver();
        }
    }
}
