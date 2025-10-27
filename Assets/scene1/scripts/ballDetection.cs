using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using TMPro;

public class ballDetection : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject ball;
    private static Vector3 player1Ball = new Vector3(4,3,0);
    private static Vector3 player2Ball = new Vector3(-4,3,0);
    private int playerTurn;
    [SerializeField]private float pointAeraY;

    //Scoring
    [SerializeField] private TMP_Text player1;
    [SerializeField] private TMP_Text player2;
    private int score1, score2;
    

    private GameObject createBall(){
        return Instantiate(ball, this.transform);
    }
    private void initializeBall(){
        
        ball.GetComponent<Rigidbody>().useGravity = false;
        ball.GetComponent<Rigidbody>().velocity = Vector3.zero;
        ball.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        
        if(playerTurn == 1) ball.transform.position = player1Ball;
        else ball.transform.position = player2Ball;
        updateTextScore();
    }

    private void updateTextScore(){
        player1.text = score1.ToString();
        player2.text = score2.ToString();
    }

    void Start()
    {
        int playerTurn = Random.Range(1,2);
        createBall();
        ball = this.transform.GetChild(0).gameObject;
        score1 = 0;
        score2 = 0;
        initializeBall();
    }

    // Update is called once per frame
    void Update()
    {  
        if(ball.transform.position.y < pointAeraY){
            if(ball.transform.position.x > 0) {
                playerTurn = 1;
                score1++;
            }
            else {
                playerTurn = 2;
                score2++;
            }
            initializeBall();
        }
    }
}
