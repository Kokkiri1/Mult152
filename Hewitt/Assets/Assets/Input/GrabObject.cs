using UnityEngine;

public class GrabObject : MonoBehaviour
{
    [Header("Object weight")]
    public float weight = 10f;

    [HideInInspector]

    public bool playerInRange = false;

    private void onTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Press E to pick up the object");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log("Player Dropped Object");
        }
    } 
}
