using UnityEngine;

public class lab5_zad1 : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 5f;

    private Vector3 startPos;
    private Vector3 endPos;
    private bool active = false;
    private bool forward = true;

    void Start()
    {
        startPos = transform.position;
        endPos = startPos + Vector3.right * distance;
    }

    void Update()
    {
        if (!active) return;

        Vector3 target = forward ? endPos : startPos;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.01f)
            forward = !forward;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            active = true;
    }
}
