using System.Collections.Generic;
using UnityEngine;

public enum Barbarian_Event
{
    PlayerDetected,
    PlayerInAttackRange,
    PlayerEvaded,
    ExecutedAttack
}

public enum Barbarian_State
{
    Patrol,
    Chasing,
    Attacking,
    Benign
}

public class Barbarian : Enemy
{
    public Barbarian_State barbarianState = Barbarian_State.Patrol; 

    void Awake()
    {
        health = 2;
    }

    
    // implement these
    public override void SelectAction()
    {
        Vector2? offset = null;
        if (barbarianState == Barbarian_State.Patrol)
        {
            var dir = Wander();
            if (dir.HasValue)
            {
                offset = GetDirectionOffset(dir.Value);
            }
        }
        else if (barbarianState == Barbarian_State.Chasing)
        {
            List<E_Direction> directionsToPlayer = GetDirectionToPlayer();
            if (directionsToPlayer != null && directionsToPlayer.Count > 0)
            {
                offset = GetDirectionOffset(PickRandomDirection(directionsToPlayer));
            }
            else
            {
                var dir = Wander();
                if (dir.HasValue)
                {
                    offset = GetDirectionOffset(dir.Value);
                }
            }
        }
        else if (barbarianState == Barbarian_State.Attacking)
        {
            List<E_Direction> directionsToPlayer = GetDirectionToPlayer();
            if (directionsToPlayer != null && directionsToPlayer.Count > 0)
            {
                PrepareAttack(PickRandomDirection(directionsToPlayer));
            }
        }
        else if (barbarianState == Barbarian_State.Benign) 
        {
            List<E_Direction> directionsToPlayer = GetDirectionToPlayer();
            if (directionsToPlayer != null && directionsToPlayer.Count > 0)
            {
                PerformAttack(PickRandomDirection(directionsToPlayer));
            }
        }

        if (offset != null)
        {
            if (offset.Value.x > 0)
            {
                isFacingRight = true;
            }
            else if (offset.Value.x < 0)
            {
                isFacingRight = false;
            }
            
            offset += currentPosition.worldPosition; 
            Move(offset.Value);
            Flip();
        }
    }
    
    private void SetState(Barbarian_State newState)
    {
        if (newState != barbarianState)
        {
            barbarianState = newState;
        }
    }

    public override void UpdateEnemyState()
    {
        if (barbarianState == Barbarian_State.Patrol)
        {
            if (CanEnemySeePlayer() && IsPlayerWithinDetectionRange())
            {
                HandleEvent(Barbarian_Event.PlayerDetected);
            }
        }
        else if (barbarianState == Barbarian_State.Chasing)
        {
            if (!CanEnemySeePlayer() || !IsPlayerWithinDetectionRange())
            {
                HandleEvent(Barbarian_Event.PlayerEvaded);
            }
            else if (IsPlayerWithinAttackRange())
            {
                HandleEvent(Barbarian_Event.PlayerInAttackRange);
            }
        }
        else if (barbarianState == Barbarian_State.Attacking)
        {
            HandleEvent(Barbarian_Event.ExecutedAttack);
        }
        else if (barbarianState == Barbarian_State.Benign)
        {
            if (CanEnemySeePlayer() && IsPlayerWithinDetectionRange())
            {
                HandleEvent(Barbarian_Event.PlayerDetected);
            }
            else
            {
                HandleEvent(Barbarian_Event.PlayerEvaded);
            }
        }
    }
    
    private void HandleEvent(Barbarian_Event e)
    {
        if (barbarianState == Barbarian_State.Patrol)
        {
            if (e == Barbarian_Event.PlayerDetected)
            {
                SetState(Barbarian_State.Chasing);
            }
        }
        else if (barbarianState == Barbarian_State.Chasing)
        {
            if (e == Barbarian_Event.PlayerEvaded)
            {
                SetState(Barbarian_State.Patrol);
            }
            else if (e == Barbarian_Event.PlayerInAttackRange)
            {
                SetState(Barbarian_State.Attacking);
            }
        }
        else if (barbarianState == Barbarian_State.Attacking)
        {
            if (e == Barbarian_Event.ExecutedAttack)
            {
                SetState(Barbarian_State.Benign);
            }
        }
        else if (barbarianState == Barbarian_State.Benign)
        {
            if (e == Barbarian_Event.PlayerDetected)
            {
                SetState(Barbarian_State.Chasing);
            }
            else if (e == Barbarian_Event.PlayerEvaded)
            {
                SetState(Barbarian_State.Patrol);
            }
        }
    }

    public override void TakeDamage()
    {
        //base.TakeDamage();
        health -= 1;
        // Debug.Log("Barbarian takes damage");
        // Debug.Log("Current health of barbarian: " + health);
        if(health <= 0)
        {
            //gsm.RemoveEnemy(this);
            SetState(Barbarian_State.Patrol);
            gameObject.SetActive(false);
            currentPosition.walkable = true;
            currentPosition.occupant = null;
            DangerIndicatorManager.instance.RemoveTilesToHighlight(this);
        }
    }
}
