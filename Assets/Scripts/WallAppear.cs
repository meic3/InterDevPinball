using UnityEngine;

public class WallAppear : MonoBehaviour
{

    [SerializeField]
    PinballBall ballScript;

    private void Start()
    {
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (ballScript.gameObject.transform.position.x <= 13)
        {
            gameObject.SetActive(true);  
        }
    }
}