using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Playermovement : MonoBehaviour
{

    public float speed = 5f;
    private Rigidbody rb;
    public float x, y;
    public float health = 100f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
      x = Input.GetAxis("Horizontal");
      y = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        Vector3 player = new Vector3 (x, 0f, y);
        rb.AddForce(player * speed, ForceMode.Impulse);
        
    }
}