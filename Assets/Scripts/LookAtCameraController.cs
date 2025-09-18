using UnityEngine;

public class LookAtCameraController : MonoBehaviour
{
    private Camera _camera;

    void Start()
    {
        _camera = Camera.main;
    }

    void Update()
    {
        LookAtTarget();
    }

    void LookAtTarget()
    {
        transform.LookAt(_camera.transform);
    }
}
