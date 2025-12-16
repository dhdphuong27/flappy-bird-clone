using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem; // [NEW] Bắt buộc thêm thư viện này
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
        highScore = PlayerPrefs.GetInt(HIGHSCORE, score);
    }

    void Start()
    {
        
    }

    void Update()
    {
        // [NEW] Đã xóa hàm Jump() ở đây.
        // Input System mới không cần kiểm tra trong mỗi khung hình (Update).
        
        LimitMaxHeight();
    }

    // [NEW] Hàm này sẽ được Component "Player Input" gọi tự động
    // Tên hàm phải đặt là On + Tên Action (Ví dụ Action là "Jump" -> OnJump)
    public void OnJump(InputValue value)
    {
        // Kiểm tra xem game có đang ở màn hình thua hay không để tránh nhảy khi đã chết
        if (loseScreen.activeSelf) return;

        // value.isPressed tương đương với Input.GetButtonDown
        if (value.isPressed)
        {
            DoJumpLogic();
        }
    }

    // Tách logic nhảy ra riêng để code gọn hơn
    void DoJumpLogic()
    {
        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 0);
        playerRb.AddForce(Vector2.up * 3.5f, ForceMode2D.Impulse);
        
        // Kiểm tra null để tránh lỗi nếu chưa gắn Audio
        if (AudioManager.singleton != null) 
            AudioManager.singleton.PlaySound(0);
    }

    void AddScore()
    {
        score++;
        scoreToAdd.text = score.ToString();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Obstacle"))
        {
            PlayerLose();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Score"))
        {
            AddScore();
            if (AudioManager.singleton != null) 
                AudioManager.singleton.PlaySound(1);
        }
    }

    private void PlayerLose()
    {
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HIGHSCORE, score);
        }
        
        if (AudioManager.singleton != null) 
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
        if (transform.position.y > maxHeightPosition)
        {
            transform.position = new Vector2(transform.position.x, maxHeightPosition);
            playerRb.gravityScale = 3f;
        }

        if (transform.position.y < maxHeightPosition)
        {
            playerRb.gravityScale = 0.6f;
        }
    }
}