using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    Animator animator;
    float jumpForce = 680.0f;
    float walkForce = 30.0f;
    float maxWalkSpeed = 2.0f;

    void Start()
    {
        Application.targetFrameRate = 60;
        rigid2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 跳躍
        if (Keyboard.current.spaceKey.wasPressedThisFrame && rigid2D.linearVelocity.y == 0)
        {
            rigid2D.AddForce(transform.up * jumpForce);
        }

        // 左右移動
        int key = 0;

        if (Keyboard.current.rightArrowKey.isPressed)
            key = 1;

        if (Keyboard.current.leftArrowKey.isPressed)
            key = -1;

        float speedX = Mathf.Abs(rigid2D.linearVelocity.x);

        if (speedX < maxWalkSpeed)
        {
            rigid2D.AddForce(transform.right * key * walkForce);
        }

        if(key != 0)
        {
            transform.localScale = new Vector3(key, 1, 1);
        }

        //根據角色速度調整動畫速度
        animator.speed = speedX / 2.0f;

        if(transform.position.y < -10)
        {
            SceneManager.LoadScene("GameScene");
        }

        
        
    }
    // 碰到雲朵
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Cloud"))
        {
            Destroy(collision.gameObject, 1.0f);
        }
    }

    
    // 抵達終點
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish"))
        {
            Debug.Log("抵達終點");

            TimerData.FinishTimer();
            SceneManager.LoadScene("ClearScene");
        }
    }
}