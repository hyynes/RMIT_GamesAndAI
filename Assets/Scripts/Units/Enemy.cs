using UnityEngine;

// generic enemy class, extend any enemies from this general method
public class Enemy : Unit
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitialisePosition();
    }

    // this method will decide class children behaviour; not sure about parameters but we can add more on if needed
    public virtual void SelectAction()
    {
    }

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
