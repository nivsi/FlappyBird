using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Vector3 moveDirection;
    private float gravity = -9.81f;
    private float jumpHeight = 4.0f;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            moveDirection = Vector3.up * jumpHeight; 
        }
        moveDirection.y += gravity * Time.deltaTime;
        transform.position += moveDirection * Time.deltaTime;
    }

    private void OnEnable()
    {
        Vector3 startPos = transform.position;
        startPos.y = 0;
        transform.position = startPos;
        moveDirection = Vector3.zero;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Obstacle")
        {
            GameManager.Instance.GameOver();
            Debug.Log($"{other.gameObject.name} obstacle make game over" );
        }
        else if (other.gameObject.tag == "ScoreZone")
        {
            GameManager.Instance.AddScore();
        }
    }

  
    
}
