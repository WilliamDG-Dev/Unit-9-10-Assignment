using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements.Experimental;

public class Meteorite : MonoBehaviour
{
    public int splitStage = 0;
    bool hitBorders = true;
    private int speed = 3;
    SpriteRenderer sr;
    GameObject player;
    Player playerScript;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        player = GameObject.FindWithTag("Player");
        playerScript = player.GetComponent<Player>();
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, -RotationLogic()));
        StartCoroutine(DisableColliders());

    }

    void Update()
    {

        if (hitBorders)
        {
            transform.position += transform.up * speed * Time.deltaTime;
        }
        else
        {
            SpawnMeteorite();
        }

    }

    void SpawnMeteorite()
    {
        MeteoriteMove();
        SetRotation();
    }

    void SetRotation()
    {
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, -RotationLogic()));
    }
    int RotationLogic()
    {
        float posX = transform.position.x;
        float posY = transform.position.y;
        if (posX < 0 && posY < 0) return Random.Range(5, 85);
        else if (posX < 0 && posY > 0) return Random.Range(95, 175);
        else if (posX > 0 && posY > 0) return Random.Range(185, 265);
        else return Random.Range(280, 350);
    }

    void MeteoriteMove()
    {
        float randX = Random.Range(-12, 12);
        float randY = Random.Range(-6, 6);

        if((randX < -10 || randX > 10) && (randY < -5 || randY > 5))
        {
            Vector2 targetPos = new Vector2(randX, randY);

            transform.position = targetPos;
        }
    }

    void MeteoriteSplit()
    {
        SetScore();
        if (transform.localScale.x > 3)
        {
            transform.localScale = transform.localScale / 2;

            Instantiate(gameObject, transform.parent);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void SetScore()
    {
        playerScript.soundEffects[2].Play();
        playerScript.score += 20;
        playerScript.scoreText.text = "Score: " + playerScript.score.ToString();
        if (playerScript.score > playerScript.highScore)
        {
            playerScript.highScore = playerScript.score;
            playerScript.highScoreText.text = "High Score: " + playerScript.highScore.ToString();
        }
    }
    IEnumerator DisableColliders()
    {
        Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), player.GetComponent<Collider2D>(), true);
        yield return new WaitForSeconds(2);
        Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), player.GetComponent<Collider2D>(), false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Borders"))
        {
            hitBorders = true;
        }
        if (other.gameObject.CompareTag("Player"))
        {
            MeteoriteSplit();
        }
        if (other.gameObject.CompareTag("Bullet"))
        {
            MeteoriteSplit();

            Destroy(other.gameObject);
        }

    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Borders"))
        {
            sr.enabled = true;
            hitBorders = false;
        }
    }
}
