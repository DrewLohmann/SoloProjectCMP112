using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform playerPos;
    private void Update()
    {
        //sets position to the player making sure camera is at a -z coord
        transform.position = new Vector3(playerPos.position.x, playerPos.position.y, -1);  
    }
}
