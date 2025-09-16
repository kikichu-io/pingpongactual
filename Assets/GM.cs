using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GM : MonoBehaviour
{
    [Header("Ball")]
    public GameObject ball;

    [Header ("Player 1")]
    public GameObject player1Paddle;
    public GameObject player1goal;

    [Header ("Player 2")]
    public GameObject player2Paddle;
    public GameObject player2goal;

    [Header("Score UI")]
    public GameObject Player1text;
    public GameObject Player2text;

    private int Player1score = 0;
    private int Player2score = 0;

    public void Player1Scored()
    {
        Player1score++;
        Player1text.GetComponent<TextMeshProUGUI>().text = Player1score.ToString();
        ResetPosition();
    }
    public void Player2Scored()
    {
        Player2score++;
        Player2text.GetComponent<TextMeshProUGUI>().text = Player2score.ToString();
        ResetPosition();
    }
    void ResetPosition()
    {
     
        ball.transform.position = Vector3.zero;
         ball.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        StartCoroutine(LaunchBallAfterDelay(1f));
    }
    IEnumerator LaunchBallAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        float x = Random.value < 0.5f ? -1f : 1f;
        float y = Random.Range(-0.5f, 0.5f);
        ball.GetComponent<Rigidbody2D>().velocity = new Vector2(x, y).normalized * 5f;
    }

}
