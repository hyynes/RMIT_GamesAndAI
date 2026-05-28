using UnityEngine;

public enum Wizard_Event
{
    PlayerDetected,
    PlayerInAttackRange,
    PlayerEvaded,
    ExecutedAttack
}

public enum Wizard_State
{
    Patrol,
    Chasing,
    Attacking,
    Benign
}

public class Wizard : Enemy
{
    public Wizard_State WizardState = Wizard_State.Patrol;
    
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
        /*
        // doing stuff during attacking state or benign state
        else if(WizardState == Wizard_State.Attacking || WizardState == Wizard_State.Benign)
        {
            
            Gr_Tile playerPosition = player.GetComponent<Player>().currentPosition;

            // Get the direction of attack
            E_Direction? DirectionShoot = null;
            // prepare to shoot on the top
            if (currentPosition.gridY < playerPosition.gridY)
            {
                DirectionShoot = E_Direction.Up;
            }
            // prepare to shoot on the bottom
            else if (currentPosition.gridY > playerPosition.gridY)
            {
                DirectionShoot = E_Direction.Down;
            }
            // prepare to shoot on the right
            else if (currentPosition.gridX < playerPosition.gridX)
            {
                DirectionShoot = E_Direction.Right;
            }
            // prepare to shoot on the left
            else if (currentPosition.gridX > playerPosition.gridX)
            {
                DirectionShoot = E_Direction.Left;   
            }

            // Prepare the attack
            if(WizardState == Wizard_State.Attacking && DirectionShoot.HasValue)
            {
                PrepareAttack(DirectionShoot.Value);
            }
            // Execute attack
            else if(WizardState == Wizard_State.Benign && DirectionShoot.HasValue)
            {
                PerformAttack(DirectionShoot.Value);
            }
        }*/


        // UI Movement and sprite flip based on the offset direction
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
            if (!CanEnemySeePlayer() || !IsPlayerWithinDetectionRange())
            {
                HandleEvent(Wizard_Event.PlayerEvaded);
            }
            else if (IsPlayerWithinAttackRange())
            {
                HandleEvent(Wizard_Event.PlayerInAttackRange);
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
            if (CanEnemySeePlayer() && IsPlayerWithinDetectionRange())
            {
                HandleEvent(Wizard_Event.PlayerDetected);
            }
            else
            {
                HandleEvent(Wizard_Event.PlayerEvaded);
            }
        }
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
            // If the wizard can attack the player
            if(WEvent == Wizard_Event.PlayerInAttackRange)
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

    }
}
