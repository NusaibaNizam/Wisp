using UnityEngine;

public class WispSplit : MonoBehaviour
{
    [SerializeField] private float splitSpeed = 5f;   // hit must be at least this fast
    [SerializeField] private int maxWisps = 8;        // never more than this many
    [SerializeField] private float splitAngle = 30f;  // how far apart the pieces fly
    [SerializeField] private float cooldown = 0.5f;   // can't split again straight away

    private Rigidbody2D rb;
    private float nextSplitTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<EdgeWake>() != null && Time.time >= nextSplitTime)
        {
            // Check if the collision speed is above the threshold
            if (FindObjectsByType<WispSplit>().Length < maxWisps && collision.relativeVelocity.magnitude >= splitSpeed)
            {

                Vector2 v = rb.linearVelocity;   // its speed after bouncing off the edge

                GameObject copy = Instantiate(gameObject, transform.position, Quaternion.identity);
                Rigidbody2D copyRb = copy.GetComponent<Rigidbody2D>();

                rb.linearVelocity = Quaternion.Euler(0, 0, splitAngle) * v;   // turn one way
                copyRb.linearVelocity = Quaternion.Euler(0, 0, -splitAngle) * v;   // turn the other

                nextSplitTime = Time.time + cooldown;
                copy.GetComponent<WispSplit>().nextSplitTime = Time.time + cooldown;
            }
        }
    }
}
