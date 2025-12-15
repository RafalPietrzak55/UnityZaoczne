using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Z4_MoveOnPlaneRB : MonoBehaviour
{
    public float speed = 6f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float h = 0f;
        float v = 0f;

        if (Input.GetKey(KeyCode.A)) h = -1f;
        if (Input.GetKey(KeyCode.D)) h = 1f;
        if (Input.GetKey(KeyCode.W)) v = 1f;
        if (Input.GetKey(KeyCode.S)) v = -1f;


        Vector3 dir = new Vector3(h, 0f, v).normalized;
        Vector3 delta = dir * speed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + delta);
    }
}
