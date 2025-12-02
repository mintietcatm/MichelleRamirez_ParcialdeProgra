using UnityEngine;

public class MoverObstaculo : MonoBehaviour
{
    public float velocidad = 5f;

    void Update()
    {
        transform.Translate(-velocidad * Time.deltaTime, 0, 0);

        if (transform.position.x < -10) //no conocia esta funcion xd
        {
            Destroy(gameObject);
        }
    }
}