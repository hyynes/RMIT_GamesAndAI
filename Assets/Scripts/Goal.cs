using UnityEngine;

public class Goal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            if (collider.gameObject.GetComponent<PlayerAgentGoalandKill>() != null)
            {
                collider.gameObject.GetComponent<PlayerAgentGoalandKill>().HandleGotoGoal();
            } else if (collider.gameObject.GetComponent<PlayerAgent2>() != null)
            {
                collider.gameObject.GetComponent<PlayerAgent2>().HandleGoToGoal();
            }
        }
    }
}
