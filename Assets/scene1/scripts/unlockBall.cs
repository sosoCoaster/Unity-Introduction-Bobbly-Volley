using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class unlockBall : MonoBehaviour
{
    private bool ball_active;
    // Start is called before the first frame update
    void Start()
    {
        ball_active = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(GetComponent<Rigidbody>().useGravity == false){
            ball_active = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        GetComponent<Rigidbody>().useGravity = true;
        if(ball_active == false) GetComponent<Rigidbody>().AddForce(new Vector3(0,0.5f,0), ForceMode.Impulse);
        ball_active = true;
        
    }
}
