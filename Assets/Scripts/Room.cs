using UnityEngine;

public class Room : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            Door[] doors = GetComponentsInChildren<Door>();
            foreach(Door door in doors)
            {
                door.gameObject.SetActive(true);
            }
        }
    }
}
