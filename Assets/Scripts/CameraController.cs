using UnityEngine;

public class CameraController : MonoBehaviour
{
    //Camera follows the player
    [SerializeField] private Transform player;
    [SerializeField] private float aheadDistance;
    [SerializeField] private float cameraSpeed;

    private float lookAhead;

    private void Update()
    {
        // Horizontal following with look ahead
        lookAhead = Mathf.Lerp(lookAhead, (aheadDistance * player.localScale.x), Time.deltaTime * cameraSpeed);

        // Vertical following (direct)
        float targetY = player.position.y;

        // Apply both horizontal and vertical positions
        transform.position = new Vector3(player.position.x + lookAhead, targetY, transform.position.z);
    }
}