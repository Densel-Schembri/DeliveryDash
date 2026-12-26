using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class Driver : MonoBehaviour
{
    [SerializeField]
    float initSteer = -45f;
    [SerializeField]
    float moveSpeed = 0.02f;
    [SerializeField]
    float rotationSpeed = 0.2f;
    [SerializeField]
    float destroyDelayTimer = 0.5f;
    [SerializeField]
    int health = 100;
    [SerializeField]
    int collisionDamage = 10;
    [SerializeField]
    TMP_Text healthText;
    [SerializeField]
    int score = 0;
    [SerializeField]
    int deliveryPoints = 10;
    [SerializeField]
    TMP_Text scoreText;
    [SerializeField]
    SpriteRenderer vanSprite;
    [SerializeField]
    float damageFlashDuration = 0.3f;
    [SerializeField]
    float gameOverDelay = 2f;
    bool isGameOver = false;
    [SerializeField]
    float speedMultiplier = 2f;
    [SerializeField]
    float boostDuration = 5f;
    float originalSpeed;
    Coroutine speedBoostCoroutine;

    bool  hasPackage;

    [SerializeField]
    AudioClip pickupSFX;

    [SerializeField]
    [Range(0, 1)]
    float pickupSFXVolume = 0.5f;

    [SerializeField]
    AudioClip deliverySFX;

    [SerializeField]
    [Range(0, 1)]
    float deliverySFXVolume = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.Rotate(0, 0, initSteer);  
        Debug.Log("Game started");  

        healthText.text = "HP: " + health;
        scoreText.text = "Score: " + score;

        originalSpeed = moveSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (isGameOver)
        {
            return;
        }

        float move = 0f;
        float rotate = 0f;

        if(Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) //up
        {
            move = 1f; 
           //Debug.Log("W key is pressed");
            // transform.Translate(0, moveSpeed, 0);
        }
        else if(Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) //down
        {
            move = -1f;
            //Debug.Log("S key is pressed");
        }

        if(Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) //left
        {
            rotate = 1f;
           //Debug.Log("A key is pressed");
        }
        else if(Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) //right
        {
            rotate = -1f;
            //Debug.Log("D key is pressed");
        }

        float moveAmount = moveSpeed * move * Time.deltaTime;
        float rotationAmount = rotationSpeed * rotate * Time.deltaTime;
        
        transform.Rotate(0, 0, rotationAmount);
        transform.Translate(0, moveAmount, 0);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        health = health - collisionDamage;

        if (health < 0)
        {
            health = 0;
        }

        healthText.text = "HP: " + health;

        vanSprite.color = Color.red;

        CancelInvoke(nameof(ResetColor));
        Invoke(nameof(ResetColor), damageFlashDuration);

        if (health == 0)
        {
            isGameOver = true;
            Invoke(nameof(LoadGameOver), gameOverDelay);
        }
    }

    void ResetColor()
    {
        vanSprite.color = Color.white;
    }

    IEnumerator SpeedBoost()
    {
        moveSpeed = originalSpeed * speedMultiplier;
        yield return new WaitForSeconds(boostDuration);
        moveSpeed = originalSpeed;
        speedBoostCoroutine = null;
    }

    void LoadGameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Debug.Log("Delivery driver entered trigger object");

        if (isGameOver)
        {
            return;
        }

        if(collision.CompareTag("pickUp") && !hasPackage)
        {
            Debug.Log("Picked up package");
            hasPackage = true;
            GetComponent<ParticleSystem>().Play();
            AudioSource.PlayClipAtPoint(pickupSFX, Camera.main.transform.position, pickupSFXVolume);
            Destroy(collision.gameObject, destroyDelayTimer);

            if (speedBoostCoroutine != null)
            {
                StopCoroutine(speedBoostCoroutine);
            }
            
            speedBoostCoroutine = StartCoroutine(SpeedBoost());
        }
        else if (collision.CompareTag("pickUp"))
        {
            Debug.Log("Already has package");
        }

        if(collision.CompareTag("monster") && hasPackage)
        {
            Debug.Log("Delivered to Monster");
            hasPackage = false;
            GetComponent<ParticleSystem>().Stop();
            AudioSource.PlayClipAtPoint(deliverySFX, Camera.main.transform.position, deliverySFXVolume);

            score = score + deliveryPoints;
            scoreText.text = "Score: " + score;
        }
     }
        
}
    
