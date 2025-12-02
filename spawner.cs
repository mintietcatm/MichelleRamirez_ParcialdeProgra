using UnityEngine;

public class SpawnerAbajo : MonoBehaviour
{
    public GameObject Obstaculo;
    public float tiempoEntreSpawn = 2f;
    float temporizador = 0f;

    void Update()
    {
        temporizador += Time.deltaTime;

        if (temporizador >= tiempoEntreSpawn)
        {
            temporizador = 0f;

            float y = Random.value > 0.5f ? -2f : 2f;

            Instantiate(Obstaculo, new Vector3(10, y, 0), Quaternion.identity);
        }
    }
}
