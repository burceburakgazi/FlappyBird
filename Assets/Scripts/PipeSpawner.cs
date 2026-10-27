
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public Rigidbody2D birdRigidbody;

    public float spawnInterval = 2f;
    public float heightRange = 0.7f;

    private float timer = 0f;

    void Update()
    {
        // Kuş henüz uçmaya başlamadıysa
        // borular oluşturulmasın.
        if (birdRigidbody == null ||
            !birdRigidbody.simulated)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnPipe();
            timer = 0f;
        }
    }

    void SpawnPipe()
    {
        // Rastgele yükseklik belirle
        float randomY =
            Random.Range(-heightRange, heightRange);

        // Ekranın sağında oluştur
        Vector3 spawnPosition =
            new Vector3(3.5f, randomY, 0f);

        Instantiate(
            pipePrefab,
            spawnPosition,
            Quaternion.identity
        );
    }
}
