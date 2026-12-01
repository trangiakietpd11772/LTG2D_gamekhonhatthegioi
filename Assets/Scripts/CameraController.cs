using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed;

    private void LateUpdate()
    {
        if(target != null)
        {
            Vector3 desiredPos = target.position + new Vector3(0f, 0f, 10f);
            Vector3 smoothPos = Vector3.Lerp(transform.position, desiredPos, smoothSpeed);

            transform.position = smoothPos;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
