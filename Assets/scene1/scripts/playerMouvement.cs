using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class playerMouvement : MonoBehaviour
{
    [SerializeField] private KeyCode jump;
    [SerializeField] private KeyCode right;
    [SerializeField] private KeyCode left;
    [SerializeField] private Animator my_animator;
    [SerializeField] private float speed;
    [SerializeField] private float aeraLimitFilet;
    [SerializeField] private float aeraLimitOut;
    [SerializeField] private float force;
    private float initialY;
    public bool isJumping = false;


    private float checkLimitations(){
        if(Math.Abs(transform.position.x) < Math.Abs(aeraLimitFilet)){
            return -speed*2;
        }
        else if(Math.Abs(transform.position.x) > Math.Abs(aeraLimitOut)){
            return -speed*2;
        }
        else{
            return speed;
        }
    }
    private void jumpPlayer(){
        if(transform.position.y <= initialY){
            Rigidbody rb = GetComponent<Rigidbody>();
            UnityEngine.Vector3 forcePulse = new UnityEngine.Vector3(0,force,0);
            rb.AddForce(forcePulse, ForceMode.Impulse);
            my_animator.SetTrigger("Jump");
            isJumping = true;
        }
        
    }
    private void movePlayer(){
        if(Input.GetKey(right)){
            transform.Translate(checkLimitations()*Time.deltaTime,0,0);
        }
        if(Input.GetKey(left)){
            transform.Translate(-checkLimitations()*Time.deltaTime,0,0);
        }
        if(Input.GetKeyDown(jump)){
            jumpPlayer();
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        initialY = transform.position.y + 0.1f;
        my_animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
        movePlayer();
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "floor" && isJumping == true){
            my_animator.SetTrigger("Jump");
            isJumping = false; 
        }
       
    }
}
