using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// HPが減ったときにモデルの色を一時的に変えるクラス
/// </summary>
[DisallowMultipleComponent]
public sealed class DamageFlash : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    [SerializeField] private Transform visualRoot;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField, Min(0.01f), Tooltip("ダメージフラッシュの持続時間")] private float duration = 0.15f;

    private readonly List<MaterialSlot> flashedSlots = new();
    private MaterialPropertyBlock flashProperties;
    private IHealth health;
    private int previousHealth;
    private Coroutine restoreRoutine;

    private void Awake()
    {
        health = GetComponent<IHealth>();
        flashProperties = new MaterialPropertyBlock();
    }

    private void OnEnable()
    {
        if (health == null) return;

        previousHealth = health.CurrentHealth;
        health.HealthChanged += OnHealthChanged;
    }

    private void Start()
    {
        // 他のコンポーネントの Awake が済んだ後の HP を基準にする。
        if (health != null) previousHealth = health.CurrentHealth;
    }

    private void OnDisable()
    {
        if (health != null) health.HealthChanged -= OnHealthChanged;

        if (restoreRoutine != null)
        {
            StopCoroutine(restoreRoutine);
            restoreRoutine = null;
        }

        RestoreColors();
    }

    /// <summary>
    /// 体力が変わった時に呼ぶ関数
    /// </summary>
    /// <param name="currentHealth"></param>
    /// <param name="maxHealth"></param>
    private void OnHealthChanged(int currentHealth, int maxHealth)
    {
        bool tookDamage = currentHealth < previousHealth;
        previousHealth = currentHealth;
        if (!tookDamage) return;

        if (flashedSlots.Count == 0) ApplyFlashToModel();
        if (flashedSlots.Count == 0) return;

        if (restoreRoutine != null) StopCoroutine(restoreRoutine);
        restoreRoutine = StartCoroutine(RestoreColorsAfterDelay());
    }

    /// <summary>
    /// モデルの色を指定の色に変える
    /// </summary>
    private void ApplyFlashToModel()
    {
        Transform root = visualRoot != null ? visualRoot : transform;

        //子オブジェクトの色も変える
        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            Material[] materials = renderer.sharedMaterials;
            for (int index = 0; index < materials.Length; index++)
            {
                Material material = materials[index];
                if (material == null) continue;

                int colorId = material.HasColor(BaseColorId) ? BaseColorId : ColorId;
                if (!material.HasColor(colorId)) continue;

                ApplyFlash(renderer, index, material, colorId);
            }
        }
    }

    /// <summary>
    /// ダメージフラッシュをする関数
    /// </summary>
    /// <param name="renderer">色を変えるオブジェクト</param>
    /// <param name="index">マテリアルのインデックス</param>
    /// <param name="material">マテリアル</param>
    /// <param name="colorId">色のID</param>
    private void ApplyFlash(Renderer renderer, int index, Material material, int colorId)
    {
        var original = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(original, index);

        if (original.isEmpty)
        {
            // スロット個別の設定がなければ Renderer 全体の上書きを引き継ぐ。
            renderer.GetPropertyBlock(flashProperties);
        }
        else
        {
            renderer.GetPropertyBlock(flashProperties, index);
        }

        Color originalColor = flashProperties.HasColor(colorId)
            ? flashProperties.GetColor(colorId)
            : material.GetColor(colorId);
        Color tint = flashColor;

        tint.a = originalColor.a;
        flashProperties.SetColor(colorId, tint);
        renderer.SetPropertyBlock(flashProperties, index);
        flashedSlots.Add(new MaterialSlot(renderer, index, original.isEmpty ? null : original));
    }

    /// <summary>
    /// 遅延後に色を元に戻す関数
    /// </summary>
    /// <returns></returns>
    private IEnumerator RestoreColorsAfterDelay()
    {
        yield return new WaitForSecondsRealtime(duration);
        restoreRoutine = null;
        RestoreColors();
    }

    /// <summary>
    /// 色を元に戻す
    /// </summary>
    private void RestoreColors()
    {
        foreach (MaterialSlot slot in flashedSlots)
        {
            if (slot.Renderer != null) slot.Renderer.SetPropertyBlock(slot.Original, slot.Index);
        }

        flashedSlots.Clear();
    }

    /// <summary>
    /// マテリアルの情報を保存
    /// </summary>
    private readonly struct MaterialSlot
    {
        public readonly Renderer Renderer;
        public readonly int Index;
        public readonly MaterialPropertyBlock Original;

        public MaterialSlot(Renderer renderer, int index, MaterialPropertyBlock original)
        {
            Renderer = renderer;
            Index = index;
            Original = original;
        }
    }
}
