using UnityEngine;

public class lab5_zad4 : MonoBehaviour
{
    public float forceMultiplier = 3f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(Vector3.up * forceMultiplier, ForceMode.Impulse);
            }
        }
    }
}
