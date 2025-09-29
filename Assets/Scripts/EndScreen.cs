using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndScreen : MonoBehaviour
{
    [SerializeField] TMP_Text finalScoreText;

    void Start()
    {
        int finalScore = PlayerPrefs.GetInt("Score", 0);
        finalScoreText.text = "Final Score: " + finalScore.ToString();

        PlayerPrefs.DeleteAll();
    }



    void Update()
    {

    }

    public void StartGame()
    {
        SceneManager.LoadScene("StartScene");
    }
}
