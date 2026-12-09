using UnityEngine;
using UnityEngine.Rendering.Universal;   // needed for Light2D

public class WispFlicker : MonoBehaviour
{
    [SerializeField] private float flickerSpeed = 10f;
    [SerializeField] private float minBrightness = 0.4f;
    [SerializeField] private float maxBrightness = 1.4f;
    private Light2D glow;
    private float baseIntensity;
    private float seed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        glow = GetComponentInChildren<Light2D>();
        baseIntensity = glow.intensity;
        seed = Random.Range(0f, 100f);
    }

    // Update is called once per frame
    void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, seed);   // smooth random value, 0 to 1
        glow.intensity =baseIntensity * Mathf.Lerp( minBrightness, maxBrightness, noise);
    }
}
