using UnityEngine;

public class lab5_zad5 : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Kontakt gracza z przeszkod¹!");
        }
    }
}
