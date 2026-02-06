using UnityEngine;

public class UIFollower : MonoBehaviour
{
    [Header("Target")]
    public Transform TargetPoint; 
    
    public Vector3 FinalOffset = Vector3.zero; 

    [Header("Settings")]
    public bool UseSmoothness = true;
    public float SmoothSpeed = 15f;

    void LateUpdate()
    {
        if (TargetPoint == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetPosition = TargetPoint.position + FinalOffset;

        if (UseSmoothness)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, SmoothSpeed * Time.deltaTime);
        }
        else
        {
            transform.position = targetPosition;
        }
        
        if (Camera.main != null)
        {
            transform.rotation = Camera.main.transform.rotation;
        }
    }
}