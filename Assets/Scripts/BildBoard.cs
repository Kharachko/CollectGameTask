using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform _camTransform;

    void Start()
    {
        _camTransform = Camera.main.transform;
    }

    void LateUpdate()
    {
        transform.rotation = _camTransform.rotation;
    }
}