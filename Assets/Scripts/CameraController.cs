using UnityEngine;

public class CameraController : MonoBehaviour
{
    private float speed = 10.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.PageUp))
        {
            transform.position = transform.position + transform.forward * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.PageDown))
        {
            Debug.Log(transform.position);
            transform.position = transform.position - transform.forward * Time.deltaTime;
        }
    }
}
