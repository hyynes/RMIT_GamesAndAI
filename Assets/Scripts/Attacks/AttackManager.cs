using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.XR;

public class AttackManager : MonoBehaviour
{
    [Header("Attacks")] public List<Attack> attacks = new List<Attack>();
    [SerializeField] private int maxAttacks = 3;

    private Unit parentUnit;
    private Gr_Tile currentPosition;
    public Gr_Grid currentGrid;

    public bool canPerformAttack;
    
    private Attack currentAttack;
    private bool isShowingAttackRange = false;
    private E_Direction selectedDirection;
    
    void Start()
    {
        parentUnit = GetComponent<Unit>();
        
        if (parentUnit == null)
        {
            Debug.LogError($"AttackManager on {transform.parent?.name} requires a Unit component on the same GameObject!");
        }
        
        if (parentUnit != null && parentUnit.currentPosition != null)
        {
            currentPosition = parentUnit.currentPosition;
        }
        
        currentGrid = FindObjectOfType<Gr_Grid>();
        
        canPerformAttack = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (parentUnit != null && parentUnit.currentPosition != null)
        {
            currentPosition = parentUnit.currentPosition;
        }
        
        // Draw attack range every frame if showing
        if (isShowingAttackRange && currentAttack != null)
        {
            currentAttack.DrawCurrentAttackRange();
        }
        
        if (!canPerformAttack)
        {
            return;
        }
        
        if (Input.GetKeyDown("1") && !parentUnit.bSelectingAttack)
        {
            parentUnit.bSelectingAttack = true;
            PerformAttack(0);
        }
        else if (Input.GetKeyDown("1") && parentUnit.bSelectingAttack)
        {
            ConfirmAttack();
        }
        
        // Cancel attack with escape
        if (Input.GetKeyDown("x") && parentUnit.bSelectingAttack)
        {
            CancelAttack();
        }
        
        // Handle direction selection while showing attack range
        if (parentUnit.bSelectingAttack && isShowingAttackRange)
        {
            if (Input.GetKeyDown("w"))
            {
                selectedDirection = E_Direction.Up;
                currentAttack.UpdateSelectedDirection(selectedDirection, currentGrid);
                Debug.Log("Selected Up direction");
            }
            else if (Input.GetKeyDown("s"))
            {
                selectedDirection = E_Direction.Down;
                currentAttack.UpdateSelectedDirection(selectedDirection, currentGrid);
                Debug.Log("Selected Down direction");
            }
            else if (Input.GetKeyDown("a"))
            {
                selectedDirection = E_Direction.Left;
                currentAttack.UpdateSelectedDirection(selectedDirection, currentGrid);
                Debug.Log("Selected Left direction");
            }
            else if (Input.GetKeyDown("d"))
            {
                selectedDirection = E_Direction.Right;
                currentAttack.UpdateSelectedDirection(selectedDirection, currentGrid);
                Debug.Log("Selected Right direction");
            }
        }
    }

    private void PerformAttack(int attackIndex)
    {
        currentAttack = attacks[attackIndex];

        if (currentAttack == null)
            return;

        // Show attack range and start persistent drawing
        currentAttack.ShowAttackRange(parentUnit.currentPosition, currentGrid);
        isShowingAttackRange = true;
        
        // Set Up as default selected direction
        selectedDirection = E_Direction.Up;
        currentAttack.UpdateSelectedDirection(selectedDirection, currentGrid);
        
        Debug.Log("Attack range shown - use WASD to select direction, Space to confirm, Escape to cancel");
    }
    
    private void ConfirmAttack()
    {
        // if there is a delay when they are attacking
        if(currentAttack.tempDelayBeforeAttack > 0)
        {
            currentAttack.tempDelayBeforeAttack = -1 ;
        }
        // if there is no delay when they are attacking, perform attack
        else
        {
            if (currentAttack != null)
            {
                // Get the effect range for the selected direction
                List<Gr_Tile> effectRange = currentAttack.getAreaOfEffect(selectedDirection, currentGrid, parentUnit.currentPosition);
            
                // Execute the attack
                currentAttack.executeAttack(effectRange);
        
                Debug.Log($"Attack executed in direction: {selectedDirection} affecting {effectRange.Count} tiles");
            }
        
            CancelAttack();
            parentUnit.bSelectingAttack = false;
            parentUnit.bJustAttacked = true;
            // reset the delay 
            currentAttack.tempDelayBeforeAttack = currentAttack.delayBeforeAttack;
        }
    }
    
    private void CancelAttack()
    {
        if (currentAttack != null)
        {
            currentAttack.StopDrawing();
        }
        isShowingAttackRange = false;
        currentAttack = null;
        Debug.Log("Attack cancelled");
    }
}