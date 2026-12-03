using UnityEngine;

/// <summary>
/// プレイヤーのカメラ
/// </summary>
[RequireComponent(typeof(Camera))]
public class PlayerCamera : MonoBehaviour
{
    [SerializeField,Tooltip("追従ターゲット")] private Transform target;
    [SerializeField, Min(0f),Tooltip("マウス感度")] private float mouseSensitivity = 3f;
    [SerializeField, Min(0.1f),Tooltip("距離")] private float distance = 5.9f;
    [SerializeField,Tooltip("フォーカス高さ")] private float focusHeight = 1f;
    [SerializeField,Tooltip("最小ピッチ")] private float minPitch = -8f;
    [SerializeField,Tooltip("最大ピッチ")] private float maxPitch = 65f;

    private float pitch;

    public float Yaw { get; private set; }

    private void Awake()
    {
        Vector3 angles = transform.eulerAngles;
        Yaw = angles.y;
        pitch = Mathf.Clamp(Mathf.DeltaAngle(0f, angles.x), minPitch, maxPitch);
    }

    private void OnEnable()
    {
        SetCursorLocked(true);
    }

    private void OnDisable()
    {
        SetCursorLocked(false);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="mouseDelta">マウスの移動量</param>
    /// <param name="releasePressed">カーソル固定解除するかどうか</param>
    /// <param name="capturePressed">カーソル再固定ボするかどうか</param>
    /// <returns></returns>
    public bool UpdateLook(Vector2 mouseDelta, bool releasePressed, bool capturePressed)
    {
        //カーソルの固定解除
        if (releasePressed)
        {
            SetCursorLocked(false);
            return false;
        }

        //カメラの固定
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (capturePressed)
            {
                SetCursorLocked(true);
            }
            return false;
        }

        //左右回転
        Yaw = Mathf.Repeat(Yaw + mouseDelta.x * mouseSensitivity, 360f);
        //上下回転
        pitch = Mathf.Clamp(pitch - mouseDelta.y * mouseSensitivity, minPitch, maxPitch);
        return true;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        //移動後にカメラを更新
        Quaternion rotation = Quaternion.Euler(pitch, Yaw, 0f);
        Vector3 focusPoint = target.position + Vector3.up * focusHeight;
        transform.SetPositionAndRotation(focusPoint - rotation * Vector3.forward * distance, rotation);
    }

    /// <summary>
    /// カメラの追従をするかどうか
    /// </summary>
    /// <param name="locked"></param>
    private static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
