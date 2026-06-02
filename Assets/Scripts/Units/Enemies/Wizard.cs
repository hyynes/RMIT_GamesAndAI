using System;
using UnityEngine;

public enum Wizard_Event
{
    PlayerDetected,
    PlayerInAttackRange,
    PlayerEvaded,
    ExecutedAttack,
    // New events for wizard
    InPlayerAttackingRange,
    escapedPlayerAttack 
}

public enum Wizard_State
{
    Patrol,
    Chasing,
    Attacking,
    Benign,
    // new state for wizard
    Fleeing
}

public class Wizard : Enemy
{
    public Wizard_State WizardState = Wizard_State.Patrol;

    void Awake()
    {
        health = 1;
    }
    
    // processing actions by state
    public override void SelectAction()
    {
        // initialize vector for moving to a space based on states
        Vector2? Distance = null;
        // doing stuff during patrol state
        if(WizardState == Wizard_State.Patrol)
        {
            // enemy getting the direction from the available options
            E_Direction? Direction = Wander();
            // update Movement variable 
            if(Direction.HasValue)
            {
                Distance = GetDirectionOffset(Direction.Value);
            }
        }
        // doing stuff during chasing state 
        else if(WizardState == Wizard_State.Chasing)
        {
            // get direction and offset based on the player
            Distance = GetDirectionOffset(PickRandomDirection(GetDirectionToPlayer()));
        }
        // doing stuff during attacking state
        else if(WizardState == Wizard_State.Attacking)
        {
            PrepareAttack(PickRandomDirection(GetDirectionToPlayer()));

        }
        // doing stuff during benign state
        else if(WizardState == Wizard_State.Benign)
        {
            PerformAttack(PickRandomDirection(GetDirectionToPlayer()));
        }

        // doing stuff in fleeing state
        else if(WizardState == Wizard_State.Fleeing)
        {
            Debug.Log("In fleeing state");
            Distance = -GetDirectionOffset(PickRandomDirection(GetDirectionToPlayer()));
        }

        if (Distance != null)
        {
            if (Distance.Value.x > 0)
            {
                isFacingRight = true;
            }
            else if (Distance.Value.x < 0)
            {
                isFacingRight = false;
            }
            
            Distance += currentPosition.worldPosition; 
            Move(Distance.Value);
            Flip();
        }
    }
    
    // conditions that lead to an event 
    public override void UpdateEnemyState()
    {
        //If it is in patrol state
        if(WizardState == Wizard_State.Patrol)
        {
            if (CanEnemySeePlayer() && IsPlayerWithinDetectionRange())
            {
                HandleEvent(Wizard_Event.PlayerDetected);
            }
        }
        // If it is in chasing state
        else if (WizardState == Wizard_State.Chasing)
        {
            if (IsPlayerWithinAttackRange())
            {
                HandleEvent(Wizard_Event.PlayerInAttackRange);
            }
            else if (isNearPlayer())
            {
                Debug.Log("Change to fleeing state");
                HandleEvent(Wizard_Event.InPlayerAttackingRange);
            }
            else if (!CanEnemySeePlayer() || !IsPlayerWithinDetectionRange())
            {
                HandleEvent(Wizard_Event.PlayerEvaded);
            }
        }
        // If it is in attacking state
        else if (WizardState == Wizard_State.Attacking)
        {
            HandleEvent(Wizard_Event.ExecutedAttack);
        }
        // If it is in benign state
        else if (WizardState == Wizard_State.Benign)
        {
            if (CanEnemySeePlayer() && IsPlayerWithinDetectionRange() && isFarfromPlayer())
            {
                HandleEvent(Wizard_Event.PlayerDetected);
            }
            else if(isNearPlayer())
            {
                HandleEvent(Wizard_Event.InPlayerAttackingRange);
            }
            else
            {
                HandleEvent(Wizard_Event.PlayerEvaded);
            }
        }
        else if (WizardState == Wizard_State.Fleeing)
        {
            if(isFarfromPlayer())
            {
                HandleEvent(Wizard_Event.escapedPlayerAttack);
            }
        }
    }
    
    // Determining whether the enemy is one tile close to the player 
    public bool isNearPlayer()
    {
        Debug.Log("Checking if player is near me");
        Gr_Tile playerPosition = player.GetComponent<Player>().currentPosition;
        Debug.Log("Distance X to player: "+ Math.Abs(playerPosition.gridX- currentPosition.gridX));
        Debug.Log("Distance y axis to player: " + Math.Abs(playerPosition.gridY- currentPosition.gridY));

        if(Math.Abs(playerPosition.gridX- currentPosition.gridX) <= 1 && Math.Abs(playerPosition.gridY- currentPosition.gridY) <= 1 )
        {
            Debug.Log("In attacking range");
            return true;
        }
        return false;
    }

    public bool isFarfromPlayer()
    {
        Debug.Log("Checking if player is near me");
        Gr_Tile playerPosition = player.GetComponent<Player>().currentPosition;
        Debug.Log("Distance X to player: "+ Math.Abs(playerPosition.gridX- currentPosition.gridX));
        Debug.Log("Distance y axis to player: " + Math.Abs(playerPosition.gridY- currentPosition.gridY));

        if(Math.Abs(playerPosition.gridX- currentPosition.gridX) > 1 || Math.Abs(playerPosition.gridY- currentPosition.gridY) > 1 )
        {
            Debug.Log("For away from range");
            return true;
        }
        return false;
    }

    // Changing states by wizard's event as parameter
    public void HandleEvent(Wizard_Event WEvent)
    {
        // handle event for patroling
        if(WizardState == Wizard_State.Patrol)
        {
            // if they detect the player within a certain range 
            if(WEvent == Wizard_Event.PlayerDetected)
            {
                // Chase a player
                WizardState = Wizard_State.Chasing;
            }
        }
        // handle event for chasing
        else if(WizardState == Wizard_State.Chasing)
        {
            // when they are chasing, if they decided to approach near the player
            if(WEvent== Wizard_Event.InPlayerAttackingRange)
            {
                Debug.Log("Change to fleeing state");
                WizardState = Wizard_State.Fleeing;
            }
            // If the wizard can attack the player
            else if(WEvent == Wizard_Event.PlayerInAttackRange)
            {
                // Go to attacking state
                WizardState = Wizard_State.Attacking;
            }
            // else if the player evade the enemy
            else if(WEvent == Wizard_Event.PlayerEvaded)
            {
                // go back to patrolling a random area
                WizardState = Wizard_State.Patrol;
            }            
        }
        // handle event for attacking 
        else if(WizardState == Wizard_State.Attacking)
        {
            // if it executed an attack
            if(WEvent == Wizard_Event.ExecutedAttack)
            {
                // it will rest in its benign state
                WizardState = Wizard_State.Benign;
            }
        }
        // handle event for benign 
        else if (WizardState == Wizard_State.Benign)
        {
            // If they are in the player's attacking range
            if(WEvent== Wizard_Event.InPlayerAttackingRange)
            {
                WizardState = Wizard_State.Fleeing;
            }
            // if the player evades the attack
            if(WEvent == Wizard_Event.PlayerEvaded)
            {
                // back to patrol
                WizardState = Wizard_State.Patrol;
            }
            // If they see the player
            else if (WEvent == Wizard_Event.PlayerDetected)
            {
                // chase the player 
                WizardState= Wizard_State.Chasing;
            }
        }
        // state change from fleeing
        else if(WizardState == Wizard_State.Fleeing)
        {
            // if the wizard successfully runs away from the player
            if(WEvent == Wizard_Event.escapedPlayerAttack)
            {
                WizardState = Wizard_State.Chasing;
            }
        }
    }
    public override void TakeDamage()
    {
        //base.TakeDamage();
        health -= 1;
        Debug.Log("Wizard takes damage");
        Debug.Log("Current health of Wizard: " + health);
        if(health <= 0)
        {
            gsm.RemoveEnemy(this);
            gameObject.SetActive(false);
            currentPosition.walkable = true;
            currentPosition.occupant = null;
            DangerIndicatorManager.instance.RemoveTilesToHighlight(this);
        }
    }
}
