using UnityEngine;

public class FondoMover : MonoBehaviour
{
    public float velocidad = 1f;

    void Update()
    {
        transform.Translate(-velocidad * Time.deltaTime, 0, 0);

        if (transform.position.x < -20)
        {
            transform.position = new Vector3(20, transform.position.y, transform.position.z);
        }
    }
}