
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Vector3 offset = new Vector3(0, 5.5f, -8f);
    public float smooth = 7f;

    private Transform target;

    public void SetTarget(Transform t)
    {
        target = t;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        transform.position = Vector3.Lerp(
            transform.position,
            target.position + offset,
            smooth * Time.deltaTime
        );

        transform.LookAt(
            target.position + new Vector3(0, 1f, 4f)
        );
    }
}
