using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public int movementSpeed;
    private int numJumps;
    private int maxNumJumps = 2;
    private Rigidbody2D rb;
    private float inputHorizontal;
    private Animator playerAnimator;
    public float jumpForce;
    public GameObject speedPowerupSprite;
    public GameObject invinciblePowerupSprite;
    public GameObject bunnyPowerupSprite;
    private bool isInvincible = false;
    private float speedTime = 5f;
    private float invincibleTime = 5f;
    private float bunnyTime = 5f;
    private bool isSpeedPowerupActive = false;
    private bool isInvinciblePowerupActive = false;
    private bool isBunnyPowerupActive = false;
    public int shurikensBlocked = 0;
    public int bombsClicked = 0;


    //Score handling
    private PlayerScore playerScoreScript;
    private GameObject gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager");
        playerScoreScript = gameManager.GetComponent<PlayerScore>();


        rb = GetComponent<Rigidbody2D>();
        playerAnimator = GetComponent<Animator>();
        speedPowerupSprite.SetActive(false);
        invinciblePowerupSprite.SetActive(false);
        bunnyPowerupSprite.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        movePlayerLateral();
        jump();
        fallDown();
        block();

        if (isSpeedPowerupActive == true)
        {
            speedTime -= Time.deltaTime;

            if (speedTime <= 0)
            {
                speedPowerupSprite.SetActive(false);
                isSpeedPowerupActive = false;
                movementSpeed = 10;
            }    
        }

        if (isBunnyPowerupActive == true)
        {
            bunnyTime -= Time.deltaTime;

            if (bunnyTime <= 0)
            {
                bunnyPowerupSprite.SetActive(false);
                isBunnyPowerupActive = false;
                jumpForce = 10;
            }
        }

        if (isInvinciblePowerupActive == true)
        {
            invincibleTime -= Time.deltaTime;

            if (invincibleTime <= 0)
            {
                invinciblePowerupSprite.SetActive(false);
                isInvinciblePowerupActive = false;
                isInvincible = false;
            }
        }
    }

    private void movePlayerLateral()
    {
        inputHorizontal = 1;
        rb.linearVelocity = new Vector2(movementSpeed * inputHorizontal, rb.linearVelocityY);

        if (inputHorizontal != 0)
        {
            playerAnimator.SetBool("isWalking", true);
            flipPlayerSprite(inputHorizontal);
        }
        else
        {
            playerAnimator.SetBool("isWalking", false);
        }
    }

    private void flipPlayerSprite(float ih)
    {
        if (ih > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else if (ih < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }

    private void jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && numJumps < maxNumJumps)
        {
            playerAnimator.SetBool("isWalking", true);
            playerAnimator.SetBool("isJumping", true);
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
            numJumps++;
        }
    }

    private void block()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            playerAnimator.SetBool("isBlocking", true);

            if (playerAnimator.GetBool("isJumping") == true)
            {
                playerAnimator.SetBool("isJumping", false);
                playerAnimator.SetBool("isBlocking", true);
            }

        }
        else
        {
            playerAnimator.SetBool("isBlocking", false);
        }
    }

    private void fallDown()
    {
        if (Input.GetKey(KeyCode.S))
        {
            rb.gravityScale = 5;
        }
        else
        {
            rb.gravityScale = 2;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            playerAnimator.SetBool("isJumping", false);
            numJumps = 0;
        }

        if (collision.gameObject.CompareTag("Shuriken"))
        {
            if (isInvincible == true || playerAnimator.GetBool("isBlocking") == true)
            {
                shurikensBlocked++;
                Destroy(collision.gameObject);
            }
            else
            {
                playerScoreScript.SaveToLeaderboard();
                SceneManager.LoadScene("Game Over");
            }
        }

        if (collision.gameObject.CompareTag("Spike"))
        {
            if (isInvincible == true)
            {
                Destroy(collision.gameObject);
            }
            else
            {
                playerScoreScript.SaveToLeaderboard();
                SceneManager.LoadScene("Game Over");
            }
        }

        if (collision.gameObject.CompareTag("Bomb"))
        {
            if (isInvincible == true)
            {
                bombsClicked++;
                Destroy(collision.gameObject);
            }
            else
            {
                playerScoreScript.SaveToLeaderboard();
                SceneManager.LoadScene("Game Over");
            }
        }

        if (collision.gameObject.CompareTag("OB"))
        {
            playerScoreScript.SaveToLeaderboard();
            SceneManager.LoadScene("Game Over");
        }

        if (collision.gameObject.CompareTag("SpeedPowerup"))
        {
            speedTime = 5f;
            ScoreData itemScore = collision.gameObject.GetComponent<ScoreData>();
            playerScoreScript.setPlayerScore(itemScore.getScoreValue());

            speedPowerupSprite.SetActive(true);
            isSpeedPowerupActive = true;
            movementSpeed = 15;
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("BigJumpPowerup"))
        {
            bunnyTime = 5f;
            ScoreData itemScore = collision.gameObject.GetComponent<ScoreData>();
            playerScoreScript.setPlayerScore(itemScore.getScoreValue());

            bunnyPowerupSprite.SetActive(true);
            isBunnyPowerupActive = true;
            jumpForce = 15;
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("InvinciblePowerup"))
        {
            invincibleTime = 5f;
            ScoreData itemScore = collision.gameObject.GetComponent<ScoreData>();
            playerScoreScript.setPlayerScore(itemScore.getScoreValue());

            invinciblePowerupSprite.SetActive(true);
            isInvinciblePowerupActive = true;
            isInvincible = true;
            Destroy(collision.gameObject);
        }
    }
}
