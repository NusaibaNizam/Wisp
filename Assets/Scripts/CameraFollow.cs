using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float smoothSpeed = 0.4f;

    private Vector3 velocity;
    private GameObject wisp;

    void LateUpdate()
    {
        if (wisp == null)
        {
            wisp = GameObject.Find("Wisp(Clone)");
            return;
        }

        Transform target = wisp.transform;
        Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, transform.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothSpeed);


    }

}
