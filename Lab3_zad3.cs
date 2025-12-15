using UnityEngine;

public class Z3_MoveSquare : MonoBehaviour
{
    public float speed = 3f;
    public float sideLength = 10f;

    private Vector3 targetPos;

    void Start()
    {
        targetPos = transform.position + transform.forward * sideLength;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPos) < 0.01f)
        {
            transform.Rotate(0f, 90f, 0f);
            targetPos = transform.position + transform.forward * sideLength;
        }
    }
}
