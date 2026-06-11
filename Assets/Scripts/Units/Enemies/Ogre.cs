using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public enum Ogre_Event
{
    PlayerDetected,
    PlayerInAttackRange,
    PlayerEvaded,
    ExecutedAttack
}

public enum Ogre_State
{
    Patrol,
    Chasing,
    Attacking,
    Benign
}

public class Ogre : Enemy
{
    public Ogre_State ogreState = Ogre_State.Patrol;

    void Awake()
    {
        health = 3;
    }
    
    public override void SelectAction()
    {
        Vector2? offset = null;
        if (ogreState == Ogre_State.Patrol)
        {
            var dir = Wander();
            if (dir.HasValue)
            {
                offset = GetDirectionOffset(dir.Value);
            }
        }
        else if (ogreState == Ogre_State.Chasing)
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
        else if (ogreState == Ogre_State.Attacking)
        {
            List<E_Direction> directionsToPlayer = GetDirectionToPlayer();
            if (directionsToPlayer != null && directionsToPlayer.Count > 0)
            {
                PrepareAttack(PickRandomDirection(directionsToPlayer));
            }
        }
        else if (ogreState == Ogre_State.Benign)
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

    private void SetState(Ogre_State newState)
    {
        if (newState != ogreState)
        {
            ogreState = newState;
        }
    }

    public override void UpdateEnemyState()
    {
        if (ogreState == Ogre_State.Patrol)
        {
            if (CanEnemySeePlayer() && IsPlayerWithinDetectionRange())
            {
                HandleEvent(Ogre_Event.PlayerDetected);
            }
        }
        else if (ogreState == Ogre_State.Chasing)
        {
            if (!CanEnemySeePlayer() || !IsPlayerWithinDetectionRange())
            {
                HandleEvent(Ogre_Event.PlayerEvaded);
            }
            else if (IsPlayerWithinAttackRange())
            {
                HandleEvent(Ogre_Event.PlayerInAttackRange);
            }
        }
        else if (ogreState == Ogre_State.Attacking)
        {
            HandleEvent(Ogre_Event.ExecutedAttack);
        }
        else if (ogreState == Ogre_State.Benign)
        {
            if (CanEnemySeePlayer() && IsPlayerWithinDetectionRange())
            {
                HandleEvent(Ogre_Event.PlayerDetected);
            }
            else
            {
                HandleEvent(Ogre_Event.PlayerEvaded);
            }
        }
    }

    private void HandleEvent(Ogre_Event e)
    {
        if (ogreState == Ogre_State.Patrol)
        {
            if (e == Ogre_Event.PlayerDetected)
            {
                SetState(Ogre_State.Chasing);
            }
        }
        else if (ogreState == Ogre_State.Chasing)
        {
            if (e == Ogre_Event.PlayerEvaded)
            {
                SetState(Ogre_State.Patrol);
            }
            else if (e == Ogre_Event.PlayerInAttackRange)
            {
                SetState(Ogre_State.Attacking);
            }
        }
        else if (ogreState == Ogre_State.Attacking)
        {
            if (e == Ogre_Event.ExecutedAttack)
            {
                SetState(Ogre_State.Benign);
            }
        }
        else if (ogreState == Ogre_State.Benign)
        {
            if (e == Ogre_Event.PlayerDetected)
            {
                SetState(Ogre_State.Chasing);
            }
            else if (e == Ogre_Event.PlayerEvaded)
            {
                SetState(Ogre_State.Patrol);
            }
        }
    }
    public override void TakeDamage()
    {
        //base.TakeDamage();
        health -= 1;
        // Debug.Log("Ogre takes damage");
        // Debug.Log("Current health of Ogre: " + health);
        if(health <= 0)
        {
            //gsm.RemoveEnemy(this);
            SetState(Ogre_State.Patrol);
            gameObject.SetActive(false);
            currentPosition.walkable = true;
            currentPosition.occupant = null;
            DangerIndicatorManager.instance.RemoveTilesToHighlight(this);

        }
    }
}
