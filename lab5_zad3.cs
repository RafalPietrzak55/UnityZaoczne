using System.Collections.Generic;
using UnityEngine;

public class lab5_zad3 : MonoBehaviour
{
    public List<Transform> points;
    public float speed = 2f;

    private int index = 0;
    private int dir = 1;

    void Update()
    {
        if (points.Count == 0) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            points[index].position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, points[index].position) < 0.01f)
        {
            if (index == points.Count - 1) dir = -1;
            if (index == 0) dir = 1;
            index += dir;
        }
    }
}
