using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PinballBall : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip wallSound;
    public AudioClip bounceSound;
    public AudioClip bounceSound2;
    public AudioClip fallSound;
    public AudioClip howaSound;
    public AudioClip coinSound;
    public AudioClip kirakiraSound;

    [SerializeField]
    Rigidbody2D myBody;
    [SerializeField] float power;
    [SerializeField] PinballManager Manager;
    [SerializeField] GameObject AppearWall;
    [SerializeField] SoundManager SoundMan;

    // Start is called before the first frame update
    void Start()
    {
        //myBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetMouseButtonDown(0))
        //{
        //    myBody.bodyType = RigidbodyType2D.Dynamic;
        //    myBody.linearVelocity = new Vector3(Random.Range(-5, 5), Random.Range(-5, 5));
        //}
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        switch(collision.gameObject.tag)
        {
            case "Bumper":
                Manager.AddScore(55);
                myBody.AddForce(transform.up * power/3);
                audioSource.PlayOneShot(bounceSound);
                break;
            case "Flipper":
                Manager.AddScore(25);
                myBody.AddForce(transform.up * power);
                audioSource.PlayOneShot(bounceSound2);
                break;
            case "Point":
                Manager.AddScore(500);
                Destroy(collision.gameObject);
                audioSource.PlayOneShot(coinSound);
                break;
            default:
                break;

        }

     

            // if (collision.CompareTag("Randomdir"))
            //{
            //    Vector2 randomDir = Random.insideUnitCircle.normalized;
            //    //myBody.linearVelocity = randomDir * myBody.linearVelocity.magnitude;
            //    myBody.AddForce(randomDir * power);
            //}
            //if (collision.CompareTag("cone"))
            //{
            //    myBody.linearVelocity += ((Vector2)collision.gameObject.transform.up * 700);
            //    Manager.AddScore(100);
            //}
            //if (collision.CompareTag("mud"))
            //{
            //    myBody.linearVelocity *= 0.5f;
            //}
        }
    private void OnTriggerEnter2D(Collider2D collision)
    {

        switch (collision.gameObject.tag)
        {
            case "Randomdir":
                Manager.AddScore(100);
                float speed = myBody.linearVelocity.magnitude;
                Vector2 randomDir = Random.insideUnitCircle.normalized;
                myBody.linearVelocity = randomDir * speed;
                audioSource.PlayOneShot(howaSound);
                //myBody.AddForce(randomDir * power);
                break;
            case "cone":
                myBody.linearVelocity += ((Vector2)collision.gameObject.transform.up * 5);
                Manager.AddScore(150);
                audioSource.PlayOneShot(bounceSound2);
                break;
            case "mud":
                myBody.linearVelocity *= 0.2f;
                Manager.AddScore(155);
                break;
            case "walle":
                AppearWall.SetActive(true);

                break;
            default:
                break;
        }
    }
}
