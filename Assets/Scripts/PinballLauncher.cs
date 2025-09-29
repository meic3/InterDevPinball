using UnityEngine;

public class PinballLauncher : MonoBehaviour
{

    SpringJoint2D mySpring;
    Rigidbody2D myBody;

    [SerializeField]
    float minDist;

    [SerializeField]
    float launchPower;

    [SerializeField]
    PinballBall ballScript;

    public AudioSource audioSource;
    public AudioClip Sound;
    public AudioClip Sound2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mySpring = GetComponent<SpringJoint2D>();
        myBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            audioSource.PlayOneShot(Sound);
            if (mySpring.distance > minDist)
            {
                mySpring.distance -= 0.01f;
            }
        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            
            myBody.AddForce(transform.up * launchPower);
            mySpring.distance = 2.5f;
            audioSource.PlayOneShot(Sound2);
        }
    }
}
