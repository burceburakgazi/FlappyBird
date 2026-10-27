
using UnityEngine;

public class BirdController : MonoBehaviour
{
    public float flapStrength = 5f;

    private Rigidbody2D rb;
    private bool gameStarted = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false;
    }

    void Update()
    {
        // Oyun bittiyse kuş kontrol edilemesin
        if (GameManager.Instance.isGameOver)
            return;

        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetMouseButtonDown(0))
        {
            if (!gameStarted)
            {
                gameStarted = true;
                rb.simulated = true;
            }

            // Kuş yukarı uçsun
            rb.linearVelocity =
                new Vector2(0f, flapStrength);
        }
    }

    // Kuş bir şeye çarptığında çalışır
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (gameStarted)
        {
            GameManager.Instance.GameOver();
        }
    }
}
