using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D playerRb;
    public GameObject loseScreen;

    private float maxHeightPosition = 4.6f;

    public float highScore;
    public int score;

    public TextMeshProUGUI scoreToAdd;
    public TextMeshProUGUI highScoreToAdd;
    String HIGHSCORE = "HIGHSCORE";

    private void Awake() 
    {
        playerRb = GetComponent<Rigidbody2D>();
        highScore =  PlayerPrefs.GetInt(HIGHSCORE, score);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       // if(Input.GetKeyDown(KeyCode.Space))
       // {
       //    playerRb.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);
            
       // }
       Jump();
       LimitMaxHeight();


    }

    void Jump()
    {
        if(Input.GetMouseButtonDown(0))
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 0);
            playerRb.AddForce(Vector2.up * 3.5f, ForceMode2D.Impulse);
            AudioManager.singleton.PlaySound(0);
        }
    }
    void AddScore()
    {
        score++;
        scoreToAdd.text = score.ToString();

    }

    private void OnCollisionEnter2D(Collision2D other) {
        
        if(other.collider.CompareTag("Obstacle"))
        {
            PlayerLose();
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        
        if(other.CompareTag("Score"))
        {
            AddScore();
            AudioManager.singleton.PlaySound(1);
        }
    }

    private void PlayerLose () 
    {
        if(score > highScore)
        {
             highScore = score;
             PlayerPrefs.SetInt(HIGHSCORE, score);
        }
        AudioManager.singleton.PlaySound(2);
        highScoreToAdd.text = "HighScore : " + highScore.ToString();
        loseScreen.SetActive(true);
        Time.timeScale = 0;
        
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void LimitMaxHeight()
    {

        if(transform.position.y > maxHeightPosition)
        {
            transform.position = new Vector2(transform.position.x, maxHeightPosition);
            playerRb.gravityScale = 3f;
        }

        if(transform.position.y < maxHeightPosition)
        {
            playerRb.gravityScale = 0.6f;
        }
    }
}
