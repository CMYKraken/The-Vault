using UnityEngine;

public class BridgePlatformSegmentBehaviour : MonoBehaviour
{
    public Vector3 targetPosition;
    public Quaternion targetRotation;
    public float movementSpeed = 3;
    public float rotationSpeed =0.2f;
    
    public bool active;
    private void Update()
    {
        if (!active) return;
        
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, Time.deltaTime *movementSpeed);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, 
            Time.deltaTime * rotationSpeed * Mathf.PI * Mathf.Rad2Deg);
    }
}
