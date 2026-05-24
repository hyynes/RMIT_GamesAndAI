using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Unit
{
    public bool isinAttack;
    public bool isinRangeAttack;

    public GameObject sword;
    bool hasDoneSomething = false;
    public MeleeAttack mA;
    public rangeAttack rA;


    Vector2[] fourDirection;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isinAttack = false;
        isinRangeAttack = false;
        InitialisePosition();
        fourDirection = new Vector2[4];
        
    }
    
    // Update is called once per frame
    void Update()
    {
        //MeleeAttack mA = new MeleeAttack();

        //commenceAttack();
        // activating melee attack
        if(Input.GetKeyDown("1") && isinAttack == false)
        {
            fourDirection = mA.showAttackRange(currentPosition,grid);
            Debug.Log("Current Position: " + currentPosition.worldPosition);
            foreach(Vector2 direction in fourDirection)
            {
               Debug.Log("Available attack"+ direction);
            }
            isinAttack = true;
        }
        if(Input.GetKeyDown(KeyCode.UpArrow) && isinAttack == true)
            {
                commenceAttack(E_Direction.Up, fourDirection[0]);
                isinAttack = false;
                fourDirection = null;
                mA.effectRange.Clear();
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow) && isinAttack == true)
            {
                commenceAttack(E_Direction.Down, fourDirection[1]);
                isinAttack = false;
                fourDirection = null;
                mA.effectRange.Clear();
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow) && isinAttack == true)
            {
                commenceAttack(E_Direction.Right, fourDirection[2]);
                isinAttack = false;
                fourDirection = null;
                mA.effectRange.Clear();

            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow) && isinAttack == true)
            {
                commenceAttack(E_Direction.Left, fourDirection[3]);
                isinAttack = false;
                fourDirection = null;
                mA.effectRange.Clear();
            }    

        // for range attack
        if(Input.GetKeyDown("2"))
        {
            fourDirection = rA.showAttackRange(currentPosition,grid);
            isinRangeAttack = true;
        }
        if(Input.GetKeyDown(KeyCode.UpArrow) && isinRangeAttack == true)
            {
                shoot(E_Direction.Up, fourDirection[0]);
                isinRangeAttack = false;
                fourDirection = null;
                mA.effectRange.Clear();
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow) && isinRangeAttack == true)
            {
                shoot(E_Direction.Down, fourDirection[1]);
                isinRangeAttack = false;
                fourDirection = null;
                mA.effectRange.Clear();
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow) && isinRangeAttack == true)
            {
                shoot(E_Direction.Right, fourDirection[2]);
                isinRangeAttack = false;
                fourDirection = null;
                mA.effectRange.Clear();

            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow) && isinRangeAttack == true)
            {
                shoot(E_Direction.Left, fourDirection[3]);
                isinRangeAttack = false;
                fourDirection = null;
                mA.effectRange.Clear();

            }

        // Activating range attacks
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
        
        if (Input.GetKeyDown("w"))
        {
            movement = new Vector2(transform.position.x, transform.position.y + 1);
        }
        else if (Input.GetKeyDown("a"))
        {
            movement = new Vector2(transform.position.x - 1, transform.position.y);
        }
        else if (Input.GetKeyDown("s"))
        {
            movement = new Vector2(transform.position.x, transform.position.y - 1);
        }
        else if (Input.GetKeyDown("d"))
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
    
    public bool commenceAttack(E_Direction direction, Vector2 attackSpot)
    {
        //MeleeAttack mA = new MeleeAttack();
        mA.sweep(direction, attackSpot, grid);
        return true;
    }

    public bool shoot(E_Direction direction, Vector2 attackSpot)
    {
        rA.shoot(grid, attackSpot, direction);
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
