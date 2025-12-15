using UnityEngine;

public class Z6_FollowCompare : MonoBehaviour
{
    public Transform target;

    public bool useSmoothDamp = true;

    [Header("SmoothDamp")]
    public float smoothTime = 0.25f;
    private Vector3 velocity = Vector3.zero;

    [Header("Lerp")]
    public float lerpSpeed = 5f;

    void Update()
    {
        if (target == null) return;

        if (useSmoothDamp)
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                target.position,
                ref velocity,
                smoothTime
            );
        }
        else
        {
            transform.position = Vector3.Lerp(
                transform.position,
                target.position,
                lerpSpeed * Time.deltaTime
            );
        }
    }
}
