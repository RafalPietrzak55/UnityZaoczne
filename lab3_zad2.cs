using UnityEngine;

public class Z2_MoveBackAndForthX : MonoBehaviour
{
    public float speed = 3f;
    public float distance = 10f;

    private Vector3 startPos;
    private Vector3 endPos;
    private bool toEnd = true;

    void Start()
    {
        startPos = transform.position;
        endPos = startPos + Vector3.right * distance;
    }

    void Update()
    {
        Vector3 target = toEnd ? endPos : startPos;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target) < 0.01f)
            toEnd = !toEnd;
    }
}
