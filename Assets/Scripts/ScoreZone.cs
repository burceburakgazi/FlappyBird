
using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("TRIGGER CALISTI: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("BIRD ALGILANDI!");

            GameManager.Instance.AddScore();

            Debug.Log("SKOR ARTIRILDI!");
        }
    }
}
