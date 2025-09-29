using UnityEngine;

public class PinballCone : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("RotateDir", 2f, 2f);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void RotateDir()
    {
        transform.Rotate(0, 0, 90);
    }
}
