using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    Vector2 StartPosition;

    private void Start()
    {
        StartPosition = transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Spikes"))
        {
            transform.position = StartPosition;
        } 
    }
}