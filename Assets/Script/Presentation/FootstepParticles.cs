using System;
using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(CharacterController))]
public sealed class FootstepParticles : MonoBehaviour
{
    [SerializeField] private ParticleSystem dust;
    [SerializeField] private Terrain terrain;
    [SerializeField] private TerrainLayer dirt;
    [SerializeField] private TerrainLayer stone;
    [SerializeField, Min(.1f)] private float stepDistance = 1.15f;
    [SerializeField, Min(0f)] private float minimumSpeed = 1.2f;
    [SerializeField] private Color dirtTint = new(.67f, .51f, .34f, .30f);
    [SerializeField] private Color grassTint = new(.56f, .55f, .35f, .12f);
    [SerializeField] private Color stoneTint = new(.65f, .63f, .58f, .18f);

    private CharacterController controller;
    private float distanceSinceStep;
    private int dirtLayer;
    private int stoneLayer;
    private bool leftFoot;
    private Vector3 previousPosition;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        TerrainLayer[] layers = terrain != null ? terrain.terrainData.terrainLayers : Array.Empty<TerrainLayer>();
        dirtLayer = Array.IndexOf(layers, dirt);
        stoneLayer = Array.IndexOf(layers, stone);
    }

    private void OnEnable()
    {
        previousPosition = transform.position;
        distanceSinceStep = 0f;
    }

    private void LateUpdate()
    {
        Vector3 motion = transform.position - previousPosition;
        previousPosition = transform.position;
        motion.y = 0f;
        float distance = motion.magnitude;
        if (dust == null || !controller.isGrounded)
        {
            distanceSinceStep = 0f;
            return;
        }
        if (distance > stepDistance * 2f || distance < minimumSpeed * Time.deltaTime) return;
        distanceSinceStep += Mathf.Min(distance, stepDistance);
        if (distanceSinceStep < stepDistance) return;
        distanceSinceStep -= stepDistance;
        leftFoot = !leftFoot;

        Vector3 sideways = Vector3.Cross(Vector3.up, motion.normalized);
        Vector3 origin = transform.position + sideways * (leftFoot ? .15f : -.15f);
        Vector3 probe = controller.bounds.min;
        origin.y = probe.y + .28f;
        if (!Physics.Raycast(origin, Vector3.down, out var hit, .60f, ~0, QueryTriggerInteraction.Ignore)) return;

        Color tint = stoneTint;
        int count = 1;
        if (terrain != null && hit.collider is TerrainCollider)
        {
            var data = terrain.terrainData;
            Vector3 relative = hit.point - terrain.GetPosition();
            int x = Mathf.Clamp(Mathf.RoundToInt(relative.x / data.size.x * (data.alphamapWidth - 1)), 0, data.alphamapWidth - 1);
            int z = Mathf.Clamp(Mathf.RoundToInt(relative.z / data.size.z * (data.alphamapHeight - 1)), 0, data.alphamapHeight - 1);
            var weights = data.GetAlphamaps(x, z, 1, 1);
            float dirtWeight = dirtLayer >= 0 ? weights[0, 0, dirtLayer] : 0f;
            float stoneWeight = stoneLayer >= 0 ? weights[0, 0, stoneLayer] : 0f;
            tint = Color.Lerp(Color.Lerp(grassTint, dirtTint, dirtWeight), stoneTint, stoneWeight);
            count = dirtWeight > .55f ? 3 : 1;
        }

        var emission = new ParticleSystem.EmitParams
        {
            position = hit.point + hit.normal * .055f,
            startColor = tint,
            applyShapeToPosition = true,
        };
        dust.Emit(emission, count);
    }
}
