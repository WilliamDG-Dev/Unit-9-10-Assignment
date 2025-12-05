using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private static bool hasGameStarted = false;
    
    private Rigidbody2D rigidBody2D;
    private Animator anim;
    private SpriteRenderer sr;
    private float horizontalInput;
    private float verticalInput;

    private float speed = 5f;
    private float turnSensitivity = 0.2f;
    private float animSensitivity = 1.5f;
    private Vector2 movement;

    public TextMeshProUGUI gameoverText;
    public TextMeshProUGUI gameWinText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public int score;
    public int highScore;
    private int lives;


    public GameObject bullet;
    public GameObject bulletPlacement;
    private float bulletSpeed = 6;



    public AudioSource[] soundEffects;

    void Start()
    {
        soundEffects = GameObject.FindGameObjectWithTag("Audio").GetComponents<AudioSource>();
        rigidBody2D = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        sr.color = Color.white;
        gameObject.GetComponent<Collider2D>().enabled = true;
        gameoverText.gameObject.SetActive(false);
        gameWinText.gameObject.SetActive(false);
        Time.timeScale = 1;
        try
        {
            highScore = PlayerPrefs.GetInt("HighScore");
            if (hasGameStarted)
            {
                score = PlayerPrefs.GetInt("Score");
                lives = PlayerPrefs.GetInt("Lives");
            }
            else
            {
                score = 0;
                lives = 3;
                hasGameStarted = true;
            }
        }
        catch
        {
            lives = 3;
            score = 0;
            highScore = 0;
        }

        livesText.text = "Lives: " + lives.ToString();
        scoreText.text = "Score: " + score.ToString();
        highScoreText.text = "High Score: " + highScore.ToString();
    }

    void Update()
    {

        horizontalInput = Input.acceleration.x * speed;
        verticalInput = Input.acceleration.y * speed;

        float clampedX = Mathf.Clamp(transform.position.x, -8, 8);
        float clampedY = Mathf.Clamp(transform.position.y, -4, 4);
        transform.position = new Vector2(clampedX, clampedY);


        AnimationController();
        ShootBullet();
        WinLevel();
    }


    void AnimationController()
    {
        if (movement.magnitude > animSensitivity)
        {
            soundEffects[1].volume = 0.75f;
            anim.SetBool("Moving", true);
        }
        else
        {
            soundEffects[1].volume = 0.25f;
            anim.SetBool("Moving", false);
        }
    }

    void FixedUpdate()
    {
        movement = new Vector2(horizontalInput, verticalInput);
        rigidBody2D.linearVelocity = movement;

        if (movement.magnitude > turnSensitivity)
        {
            float turnSpeed = 0.1f;
            Quaternion currentRot = transform.rotation;
            Quaternion targetRot = Quaternion.LookRotation(transform.forward, movement);
            transform.rotation = Quaternion.Slerp(currentRot, targetRot, turnSpeed);
        }
    }

    void LostLife()
    {
        if (lives > 1)
        {
            lives--;
            livesText.text = "Lives: " + lives.ToString();
            transform.position = Vector3.zero;
            anim.SetBool("Respawning", true);
            gameObject.GetComponent<Collider2D>().enabled = false;
            StartCoroutine(AnimWaitSeconds(3));
        }
        else
        {
            livesText.text = "Lives: 0";
            gameObject.GetComponent<Collider2D>().enabled = false;
            lives = 3;
            score = 0;
            gameoverText.gameObject.SetActive(true);
            soundEffects[0].Stop();
            soundEffects[1].Stop();
            soundEffects[2].Stop();
            soundEffects[3].Play();
            soundEffects[4].Stop();
            Time.timeScale = 0.05f;
            StartCoroutine(GameOverWaitSeconds(soundEffects[3].clip.length * 0.05f));
        }
    }
    void WinLevel()
    {
        GameObject meteorite = GameObject.FindGameObjectWithTag("Meteorite");
        if (meteorite == null)
        {
            gameWinText.gameObject.SetActive(true);
            StartCoroutine(GameOverWaitSeconds(3));
        }
    }
    void ShootBullet()
    {
        if(Input.GetMouseButtonDown(0))
        {
            GameObject bulletClone = Instantiate(bullet, bulletPlacement.transform.position, bulletPlacement.transform.rotation);
            Rigidbody2D bulletRB = bulletClone.GetComponent<Rigidbody2D>();
            bulletRB.linearVelocity = bulletClone.transform.up * bulletSpeed;
            soundEffects[4].Play();
            StartCoroutine(DestroyBullet(bulletClone));
        }
    }
    IEnumerator AnimWaitSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        anim.SetBool("Respawning", false);
        gameObject.GetComponent<Collider2D>().enabled = true;
    }
    IEnumerator GameOverWaitSeconds(float seconds)
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.SetInt("Lives", lives);
        PlayerPrefs.SetInt("Score", score);
        yield return new WaitForSeconds(seconds);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    IEnumerator DestroyBullet(GameObject bullet)
    {
        yield return new WaitForSeconds(3);
        Destroy(bullet);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Meteorite"))
        {
            LostLife();
        }
    }
}
