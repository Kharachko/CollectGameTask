using UnityEngine;

public class CameraAdapter : MonoBehaviour
{
    [SerializeField] private float platformWidth = 10f;
    [SerializeField] private float platformHeight = 16f;
    
    void Start()
    {
        AdjustCamera();
    }

    void AdjustCamera()
    {
        Camera cam = GetComponent<Camera>();
        if (cam == null) return;

        float screenAspect = (float)Screen.width / Screen.height;
        float platformAspect = platformWidth / platformHeight;

        if (cam.orthographic)
        {
            if (screenAspect < platformAspect)
            {
                cam.orthographicSize = platformWidth / (2f * screenAspect);
            }
            else
            {
                cam.orthographicSize = platformHeight / 2f;
            }
        }
    }
}
