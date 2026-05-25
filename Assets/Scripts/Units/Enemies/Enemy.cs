using System.Collections.Generic;
using UnityEngine;

// generic enemy class, extend any enemies from this general method
public abstract class Enemy : Unit
{
    // store a reference to the player here (for fsm behaviours)
    [HideInInspector] public GameObject player;
    [HideInInspector] public bool bCannotAttackOrMove = false;
    [HideInInspector] public bool bJustAttacked = false;

    // set this attack in inspector
    public Attack attack;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grGrid = FindFirstObjectByType<Gr_Grid>();
        player =  GameObject.FindWithTag("Player");
        InitialisePosition();
    }

    // this method will decide class children behaviour; not sure about parameters but we can add more on if needed (this is basically FSM_State from the previous assignment)
    public abstract void SelectAction();

    // this method executes the enemy's attack
    public void PerformAttack(E_Direction direction)
    {
        List<Gr_Tile> effectRange = attack.getAreaOfEffect(direction, grGrid, currentPosition);
        attack.executeAttack(effectRange);
        bJustAttacked = true;
    }
    
    // this method would call a method in the enemy to update their fsm accordingly (basically fixedupdateevents() from the previous assignment)
    public abstract void UpdateEnemyState();
    
    // this method HAS PLACEHOLDER CODE, WILL UPDATE to fsm behaviours
    public override void ProcessAction()
    {
        if (!bCannotAttackOrMove)
        {
            Vector2 movement = new Vector2(transform.position.x, transform.position.y - 1);
            if (grGrid.IsTileWalkable(movement))
            Move(movement);
        }
    }
}
