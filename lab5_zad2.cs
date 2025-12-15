using UnityEngine;

public class lab5_zad2 : MonoBehaviour
{
    public Vector3 openOffset = new Vector3(2, 0, 0);
    public float speed = 2f;

    private Vector3 closedPos;
    private Vector3 openPos;
    private bool open = false;

    void Start()
    {
        closedPos = transform.position;
        openPos = closedPos + openOffset;
    }

    void Update()
    {
        Vector3 target = open ? openPos : closedPos;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            open = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            open = false;
    }
}
