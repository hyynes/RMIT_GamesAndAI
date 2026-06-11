using System;
using System.Collections.Generic;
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
    Vector2? Distance = null;
    
    if(WizardState == Wizard_State.Patrol)
    {
        E_Direction? Direction = Wander();
        if(Direction.HasValue)
        {
            Distance = GetDirectionOffset(Direction.Value);
        }
    }
    else if(WizardState == Wizard_State.Chasing)
    {
        List<E_Direction> directionsToPlayer = GetDirectionToPlayer();
        if (directionsToPlayer != null && directionsToPlayer.Count > 0)
        {
            Distance = GetDirectionOffset(PickRandomDirection(directionsToPlayer));
        }
        // If no valid direction to player, just wander
        else
        {
            E_Direction? Direction = Wander();
            if(Direction.HasValue)
            {
                Distance = GetDirectionOffset(Direction.Value);
            }
        }
    }
    else if(WizardState == Wizard_State.Attacking)
    {
        List<E_Direction> directionsToPlayer = GetDirectionToPlayer();
        if (directionsToPlayer != null && directionsToPlayer.Count > 0)
        {
            PrepareAttack(PickRandomDirection(directionsToPlayer));
        }
    }
    else if(WizardState == Wizard_State.Benign)
    {
        List<E_Direction> directionsToPlayer = GetDirectionToPlayer();
        if (directionsToPlayer != null && directionsToPlayer.Count > 0)
        {
            PerformAttack(PickRandomDirection(directionsToPlayer));
        }
    }
    else if(WizardState == Wizard_State.Fleeing)
    {
        List<E_Direction> directionsToPlayer = GetDirectionToPlayer();
        if (directionsToPlayer != null && directionsToPlayer.Count > 0)
        {
            Vector2 fleeDirection = -GetDirectionOffset(PickRandomDirection(directionsToPlayer));
            Distance = fleeDirection;
        }
        else
        {
            E_Direction? Direction = Wander();
            if(Direction.HasValue)
            {
                Distance = GetDirectionOffset(Direction.Value);
            }
        }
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
        Gr_Tile playerPosition = player.GetComponent<Player>().currentPosition;

        if(Math.Abs(playerPosition.worldPosition.x - currentPosition.worldPosition.x) <= 1 && Math.Abs(playerPosition.worldPosition.y - currentPosition.worldPosition.y) <= 1 )
        {
            return true;
        }
        return false;
    }

    public bool isFarfromPlayer()
    {
        Gr_Tile playerPosition = player.GetComponent<Player>().currentPosition;

        if(Math.Abs(playerPosition.worldPosition.x - currentPosition.worldPosition.x) > 1 || Math.Abs(playerPosition.worldPosition.y - currentPosition.worldPosition.y) > 1 )
        {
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
        // Debug.Log("Wizard takes damage");
        // Debug.Log("Current health of Wizard: " + health);
        if(health <= 0)
        {
            //gsm.RemoveEnemy(this);
            WizardState = Wizard_State.Patrol;
            gameObject.SetActive(false);
            if (currentPosition != null)
            {
                currentPosition.walkable = true;
                currentPosition.occupant = null;
            }
            DangerIndicatorManager.instance.RemoveTilesToHighlight(this);
            
            gameObject.SetActive(false);
        }
    }
}
