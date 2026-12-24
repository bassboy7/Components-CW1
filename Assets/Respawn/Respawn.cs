using UnityEngine;

public class Respawn : MonoBehaviour
{
    public static Respawn Instance;
    public Transform respawnPoint;

    private void Awake()
    {
        Instance = this;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player has entered the respawn trigger.");
            other.transform.position = respawnPoint.position;
        }
    }
}
