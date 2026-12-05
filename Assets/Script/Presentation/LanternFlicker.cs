using UnityEngine;

[DisallowMultipleComponent]
public sealed class LanternFlicker : MonoBehaviour
{
    [SerializeField] private Light[] lanterns;
    [SerializeField, Range(0f, .15f)] private float intensityVariation = .065f;
    [SerializeField, Min(.1f)] private float flickerSpeed = 1.45f;

    private float[] baseIntensities;
    private float nextUpdate;

    private void OnEnable()
    {
        if (lanterns == null) return;
        baseIntensities = new float[lanterns.Length];
        for (int i = 0; i < lanterns.Length; i++)
        {
            if (lanterns[i] != null) baseIntensities[i] = lanterns[i].intensity;
        }
    }

    private void Update()
    {
        if (baseIntensities == null || Time.time < nextUpdate) return;
        nextUpdate = Time.time + .05f;
        for (int i = 0; i < baseIntensities.Length; i++)
        {
            var light = lanterns[i];
            if (light == null) continue;
            float variation = Mathf.PerlinNoise(7.17f * i, Time.time * flickerSpeed) * 2f - 1f;
            light.intensity = baseIntensities[i] * (1f + intensityVariation * variation);
        }
    }

    private void OnDisable()
    {
        if (baseIntensities == null) return;
        for (int i = 0; i < baseIntensities.Length; i++)
        {
            if (lanterns[i] != null) lanterns[i].intensity = baseIntensities[i];
        }
        baseIntensities = null;
    }
}
