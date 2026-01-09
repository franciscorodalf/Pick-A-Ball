using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;


public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private float movementX;
    private float movementY;
    public float speed = 10; 
    private int count;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0; 
        SetCountText();
    winTextObject.SetActive(false);


    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();

        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);

        rb.AddForce(movement * speed);
    }

     void OnTriggerEnter (Collider other) 
   {
       if (other.gameObject.CompareTag("PickUp")) 
       {
            count = count + 1;
           other.gameObject.SetActive(false);
           SetCountText();
       }
   }

      void SetCountText() 
   {
       countText.text =  "Count: " + count.ToString();
          if (count >= 15)
       {
           winTextObject.SetActive(true);
       }
   }
}