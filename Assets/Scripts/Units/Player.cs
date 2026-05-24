using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class Player : Unit
{
    public GameObject sword;
    bool hasDoneSomething = false;


    Gr_Tile[] fourDirection;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitialisePosition();
        // Debug.Log("Player's position = (" + currentPosition.gridX + ", " + currentPosition.gridY + ")");
        fourDirection = new Gr_Tile[4];
        
    }
    
    // Update is called once per frame
    void Update()
    {
        // MeleeAttack mA = new MeleeAttack();

        //commenceAttack();
        // if(Input.GetKeyDown("1") && isinAttack == false)
        // {
        //     Debug.Log("Trying to Melee");
        //     fourDirection = mA.showAttackRange(currentPosition,grGrid);
        //     foreach(Gr_Tile direction in fourDirection)
        //     {
        //        Debug.Log("Available attack"+ direction.worldPosition);
        //     }
        //     isinAttack = true;
        // }
        // if(Input.GetKeyDown(KeyCode.UpArrow) && isinAttack == true)
        //     {
        //         commenceAttack(E_Direction.Up, fourDirection[0]);
        //         isinAttack = false;
        //         fourDirection = new Gr_Tile[4];
        //         mA.effectRange = null;
        //     }
        //     else if (Input.GetKeyDown(KeyCode.DownArrow) && isinAttack == true)
        //     {
        //         commenceAttack(E_Direction.Down, fourDirection[1]);
        //         isinAttack = false;
        //         fourDirection = new Gr_Tile[4];
        //         mA.effectRange = null;
        //
        //     }
        //     else if (Input.GetKeyDown(KeyCode.RightArrow) && isinAttack == true)
        //     {
        //         commenceAttack(E_Direction.Right, fourDirection[2]);
        //         isinAttack = false;
        //         fourDirection = new Gr_Tile[4];
        //         mA.effectRange = null;
        //
        //     }
        //     else if (Input.GetKeyDown(KeyCode.LeftArrow) && isinAttack == true)
        //     {
        //         commenceAttack(E_Direction.Left, fourDirection[3]);
        //         isinAttack = false;
        //         fourDirection = new Gr_Tile[4];
        //         mA.effectRange= null;
        //     }
        
        ProcessAction();
    }

    public override void ProcessAction()
    {
        hasDoneSomething = ProcessMovement();

        if (hasDoneSomething)
        {
            GameStateManager.instance.ProcessAllEnemyActions();
        }
    }

    public bool ProcessMovement()
    {
        Vector2? movement = null;
        if (Input.GetKeyDown("w") && !bSelectingAttack)
        {
            movement = new Vector2(transform.position.x, transform.position.y + 1);
        }
        
        if (Input.GetKeyDown("a") && !bSelectingAttack)
        {
            movement = new Vector2(transform.position.x - 1, transform.position.y);
        }
        
        if (Input.GetKeyDown("s") && !bSelectingAttack)
        {
            movement = new Vector2(transform.position.x, transform.position.y - 1);
        }
        
        if (Input.GetKeyDown("d") && !bSelectingAttack)
        {
            movement = new Vector2(transform.position.x + 1, transform.position.y);
        }

        if (movement.HasValue && grGrid.IsTileWalkable(movement.Value))
        {
            Move(movement.Value);
            Debug.Log("Player's position = (" + currentPosition.gridX + ", " + currentPosition.gridY + ")");
            return true;
        }

        return false;
    }
    
    public bool commenceAttack(E_Direction direction, Gr_Tile attackSpot)
    {
        
        return true;
    }

    /*
    public void sweepAttack(GridTile[] availableDirection, MeleeAttack mA)
    {
        //GridTile[] ranges = showAttackRange(currentPosition, currentBody);

         // horizontal sweep 
        if(Input.GetKeyDown(KeyCode.UpArrow)&& isAttack)
        {
            Debug.Log("Sweep Left: " +new Vector2(availableDirection[0].gridX+1, availableDirection[0].gridY));
            Debug.Log("Sweep Right: " + new Vector2(availableDirection[0].gridX-1, availableDirection[0].gridY));
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x-1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x+1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[0].gridX-1, availableDirection[0].gridY)));
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[0].gridX+1, availableDirection[0].gridY)));
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[0].gridX, availableDirection[0].gridY)));
            Debug.Log("Added ranges");
            foreach(GridTile tile in mA.effectRange)
            {
                Debug.Log("Effected:" + tile);
            }
            // Marking effected tiles: to be implemented 
            isAttack = false;
        }
        else if(Input.GetKeyDown(KeyCode.DownArrow) && isAttack)
        {
            Debug.Log("Sweep Left: " +new Vector2(availableDirection[1].gridX+1, availableDirection[1].gridY));
            Debug.Log("Sweep Right: " + new Vector2(availableDirection[1].gridX-1, availableDirection[1].gridY));
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x-1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x+1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[1].gridX-1, availableDirection[1].gridY)));
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[1].gridX+1, availableDirection[1].gridY)));
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[1].gridX, availableDirection[1].gridY)));
            Debug.Log("Added ranges");
            foreach(GridTile tile in mA.effectRange)
            {
                Debug.Log("Effected:" + tile);
            }
            isAttack = false;
        }
        // vertical sweep
        else if(Input.GetKeyDown(KeyCode.RightArrow) && isAttack)
        {
            Debug.Log("Sweep Top: " +new Vector2(availableDirection[2].gridX, availableDirection[2].gridY+1));
            Debug.Log("Sweep Bottom: " + new Vector2(availableDirection[2].gridX, availableDirection[2].gridY-1));
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x-1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x+1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[2].gridX, availableDirection[2].gridY)));
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[2].gridX, availableDirection[2].gridY+1)));
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[2].gridX, availableDirection[2].gridY-1)));
            Debug.Log("Added ranges");
            foreach(GridTile tile in mA.effectRange)
            {
                Debug.Log("Effected:" + tile);
            }
            isAttack = false;
        }
        else if(Input.GetKeyDown(KeyCode.LeftArrow) && isAttack)
        {
            Debug.Log("Sweep Top: " +new Vector2(availableDirection[3].gridX, availableDirection[3].gridY+1));
            Debug.Log("Sweep Bottom: " + new Vector2(availableDirection[3].gridX, availableDirection[3].gridY-1));
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x-1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x+1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[3].gridX, availableDirection[3].gridY)));
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[3].gridX, availableDirection[3].gridY+1)));
            mA.effectRange.Add(grid.NodeFromWorldPoint(new Vector2(availableDirection[3].gridX, availableDirection[3].gridY-1)));
            Debug.Log("Added ranges");
            foreach(GridTile tile in mA.effectRange)
            {
                Debug.Log("Effected:" + tile);
            }
            isAttack = false;
        }
        else
        {
            Debug.Log("Nothing is pressed");
           //return;
        }
        //return false;
    }*/

}
