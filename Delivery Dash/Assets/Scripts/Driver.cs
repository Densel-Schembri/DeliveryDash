using UnityEngine;

public class Driver : MonoBehaviour
{
    float initSteer = 45f;
    float moveSpeed = 0.05f;
    float rotationSpeed = 0.2f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.Rotate(0, 0, initSteer);    
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, -rotationSpeed);
        transform.Translate(0, moveSpeed, 0);
    }
}
