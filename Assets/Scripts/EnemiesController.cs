using UnityEngine;

public class EnemyController_2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float rotSpeed = 100f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Quaternion rotation = Quaternion.Euler(0, 0, -rotSpeed * Time.deltaTime);
        transform.localRotation *= rotation;
    }
}
