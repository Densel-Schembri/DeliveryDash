using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField]
    float initSteer = -45f;
    [SerializeField]
    float moveSpeed = 0.02f;
    [SerializeField]
    float rotationSpeed = 0.2f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.Rotate(0, 0, initSteer);    
    }

    // Update is called once per frame
    void Update()
    {
        
        float move = 0f;
        float rotate = 0f;

        if(Keyboard.current.wKey.isPressed) //up
        {
            move = 1f; 
            Debug.Log("W key is pressed");
            // transform.Translate(0, moveSpeed, 0);
        }
        else if(Keyboard.current.sKey.isPressed) //down
        {
            move = -1f;
            Debug.Log("S key is pressed");
        }
        else if(Keyboard.current.aKey.isPressed) //left
        {
            rotate = 1f;
            Debug.Log("A key is pressed");
        }
        else if(Keyboard.current.dKey.isPressed) //right
        {
            rotate = -1f;
            Debug.Log("D key is pressed");
        }

        float moveAmount = moveSpeed * move * Time.deltaTime;
        float rotationAmount = rotationSpeed * rotate * Time.deltaTime;
        
        transform.Rotate(0, 0, rotationAmount);
        transform.Translate(0, moveAmount, 0);
    }
}
