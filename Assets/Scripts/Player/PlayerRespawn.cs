using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private AudioClip checkpoint;
    private Transform currentCheckpoint;
    private Health playerHealth;
    private Vector3 startingPosition;

    private void Awake()
    {
        playerHealth = GetComponent<Health>();
        startingPosition = transform.position;
    }

    public void Respawn()
    {
        // Safety check: If they haven't hit a checkpoint, don't move them (or move to a start point)
        if (currentCheckpoint == null)
        {
            transform.position = startingPosition;
        }
        else
        {
            transform.position = currentCheckpoint.position;
        }

        playerHealth.Respawn();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Checkpoint")
        {
            currentCheckpoint = collision.transform;
            collision.GetComponent<Collider2D>().enabled = false;
            //collision.GetComponent<Animator>().SetTrigger("activate");
        }
    }

    private void Start()
    {
        // When a new scene loads, look for an object tagged "SpawnPoint"
        GameObject spawnPoint = GameObject.FindGameObjectWithTag("SpawnPoint");

        if (spawnPoint != null)
        {
            // Move the player to that point immediately
            transform.position = spawnPoint.transform.position;

            // Also update our 'startingPosition' so if we die before hitting 
            // a checkpoint in this new room, we return to this door!
            startingPosition = spawnPoint.transform.position;
        }
    }
}
