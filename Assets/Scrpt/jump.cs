using UnityEngine;

public class DoorController : MonoBehaviour
{
        
    public GameObject player;  
    public GameObject key;     
    public GameObject door;    
    public GameObject openDoor; 
    private bool hasKey = false; 

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == key)
        {
            hasKey = true; 
            Destroy(key); 
        }

        if (other.gameObject == player && hasKey)
        {
            OpenDoor(); 
        }
    }

    void OpenDoor()
    {
        door.SetActive(false);

        openDoor.SetActive(true);
    }
}
