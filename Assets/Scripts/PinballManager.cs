using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PinballManager : MonoBehaviour
{
    [SerializeField]
    TMP_Text scoreText;
    [SerializeField]
    TMP_Text hpText;
    int score;
    int health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = PlayerPrefs.GetInt("Score", 0);
        health = PlayerPrefs.GetInt("HP", 3);

        scoreText.text = "Score:" + score.ToString();
        hpText.text = "HP:" + health.ToString();
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddScore(int point)
    {
        score += point;
        scoreText.text = "Score:" + score.ToString();
        PlayerPrefs.SetInt("Score", score);
    }

    public void MinusHealth(int point)
    {
        health -= point;
        hpText.text = "HP:" + health.ToString();
        PlayerPrefs.SetInt("HP", health);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Ball"))
        {
            health--;
            hpText.text = "HP:" + health.ToString();
            if (health > 0)
            {
                PlayerPrefs.SetInt("Score", score);
                PlayerPrefs.SetInt("HP", health);
                SceneManager.LoadScene("SampleScene");
            }

            if (health == 0)
            {
                PlayerPrefs.SetInt("Score", score); 
                SceneManager.LoadScene("EndScene");
            }


        }
    }
}
