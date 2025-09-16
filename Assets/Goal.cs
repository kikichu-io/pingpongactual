using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Goal : MonoBehaviour
{
    public bool isPlayer1Goal;
    private GM gameManager;

    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GM>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            if (!isPlayer1Goal)
            {
                Debug.Log("Player 1 Scored...");
                gameManager.Player1Scored();
            }
            else
            {
                Debug.Log("Player 2 Scored...");
                gameManager.Player2Scored();
            }
        }
    }
}