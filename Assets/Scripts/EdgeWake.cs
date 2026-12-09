using UnityEngine;

public class EdgeWake : MonoBehaviour
{
    [SerializeField] private float wakeForce = 4f;
    [SerializeField] private Color wakeColor = Color.gold;
    [SerializeField] private Material awakeMaterial;
    private SpriteRenderer spriteRenderer;
    private bool isAwake = false;
    
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        float collisionForce = collision.relativeVelocity.magnitude;
        if (!isAwake && collisionForce >= wakeForce)
        {
            isAwake = true;
            spriteRenderer.color = wakeColor;
            spriteRenderer.material = awakeMaterial;
        }
    }
}
