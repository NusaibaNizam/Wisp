using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float smoothSpeed = 0.4f;
    [SerializeField] private Vector2 boundsMin = new Vector2(-12.5f, -12.5f);
    [SerializeField] private Vector2 boundsMax = new Vector2(12.5f, 12.5f);

    private Vector3 velocity;
    private GameObject wisp;
    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (wisp == null)
        {
            wisp = GameObject.Find("Wisp(Clone)");
            return;
        }

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        Transform target = wisp.transform;
        Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, transform.position.z);
        desiredPosition.x = Mathf.Clamp(desiredPosition.x, boundsMin.x + halfWidth, boundsMax.x - halfWidth);
        desiredPosition.y = Mathf.Clamp(desiredPosition.y, boundsMin.y + halfHeight, boundsMax.y - halfHeight);
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothSpeed);


    }

}
