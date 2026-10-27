
using UnityEngine;

public class PipeMover : MonoBehaviour
{
    public float moveSpeed = 1.5f;

    void Update()
    {
        // Boruları sola hareket ettir
        transform.position +=
            Vector3.left * moveSpeed * Time.deltaTime;

        // Ekranın solundan çıkınca boruları sil
        if (transform.position.x < -4f)
        {
            Destroy(gameObject);
        }
    }
}
