using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScreen : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip buttonSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartGame()
    {
        audioSource.PlayOneShot(buttonSound);
        SceneManager.LoadScene("SampleScene");
        
    }
}
