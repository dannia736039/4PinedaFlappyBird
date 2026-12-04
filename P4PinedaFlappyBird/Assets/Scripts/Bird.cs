using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bird : MonoBehaviour {

    public float upForce = 400f;

    private bool isDead = false;
    private Rigidbody rb2d;

    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
            if (isDead == false)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    rb2d.velocity = Vector2.zero;
                    rb2d.AddForce (new Vector2 (0, upForce));
                }
            }   
                        
    }

    private void OnCollisionEnter2D()
    {
        isDead = true;
    }
}
