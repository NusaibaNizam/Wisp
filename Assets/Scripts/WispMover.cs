using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody2D))]
public class WispMover : MonoBehaviour
{
    [SerializeField] private float force = 10f;
    private Rigidbody2D rb;
    private Vector2 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Pointer.current != null && Pointer.current.press.isPressed)
        {
            Vector3 fingerPosition = Camera.main.ScreenToWorldPoint(Pointer.current.position.ReadValue());
            fingerPosition.z = 0;
            float pullStrength = Mathf.Clamp01(Vector2.Distance(fingerPosition, transform.position)/0.3f);
            direction = (fingerPosition - transform.position).normalized * pullStrength;
        }
        else
        {
            direction = Vector2.zero;
        }
    }

    void FixedUpdate()
    {
        rb.AddForce(direction * force);
    }
}
