using UnityEngine;

/// <summary>
/// プレイヤーのカメラ
/// </summary>
[RequireComponent(typeof(Camera))]
public class PlayerCamera : MonoBehaviour
{
    private const float LockOnReleaseSpeed = 8f;
    private const float LockOnFramingDuration = 0.3f;
    private const float LockOnEnemyViewportY = 0.6f;
    private const float LockOnCloseDepthRatio = 2f / 3f;

    [SerializeField,Tooltip("追従ターゲット")] private Transform target;
    [SerializeField, Min(0f),Tooltip("マウス感度")] private float mouseSensitivity = 3f;
    [SerializeField, Min(0.1f),Tooltip("距離")] private float distance = 5.9f;
    [SerializeField,Tooltip("フォーカス高さ")] private float focusHeight = 1f;
    [SerializeField,Tooltip("最小ピッチ")] private float minPitch = -8f;
    [SerializeField,Tooltip("最大ピッチ")] private float maxPitch = 65f;

    private float inputYaw;
    private float pitch;
    private Transform lockOnTarget;
    private float lockOnFramingTime;
    private Quaternion lockOnStartRotation;
    private Vector3 lockOnStartOffset;
    private Quaternion orbitRotation;
    private Vector3 orbitOffset;

    public float Yaw => lockOnTarget != null ? orbitRotation.eulerAngles.y : inputYaw;
    public Camera ViewCamera { get; private set; }

    private void Awake()
    {
        ViewCamera = GetComponent<Camera>();
        Vector3 angles = transform.eulerAngles;
        inputYaw = angles.y;
        pitch = Mathf.Clamp(Mathf.DeltaAngle(0f, angles.x), minPitch, maxPitch);
        orbitRotation = Quaternion.Euler(pitch, inputYaw, 0f);
        orbitOffset = Vector3.back * distance;
    }

    private void OnEnable()
    {
        SetCursorLocked(true);
    }

    private void OnDisable()
    {
        SetCursorLocked(false);
    }

    public void SetLockOnTarget(Transform lockOnTarget)
    {
        if (ReferenceEquals(this.lockOnTarget, lockOnTarget))
        {
            return;
        }

        if (lockOnTarget == null)
        {
            Vector3 angles = orbitRotation.eulerAngles;
            inputYaw = angles.y;
            pitch = Mathf.Clamp(Mathf.DeltaAngle(0f, angles.x), minPitch, maxPitch);
        }
        else
        {
            lockOnStartRotation = orbitRotation;
            lockOnStartOffset = orbitOffset;
            lockOnFramingTime = 0f;
        }

        this.lockOnTarget = lockOnTarget;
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

        if (lockOnTarget == null)
        {
            inputYaw = Mathf.Repeat(inputYaw + mouseDelta.x * mouseSensitivity, 360f);
            pitch = Mathf.Clamp(pitch - mouseDelta.y * mouseSensitivity, minPitch, maxPitch);
        }
        return true;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        // 移動後のプレイヤーと敵の位置から、このフレームの構図を求める。
        Vector3 focusPoint = target.position + Vector3.up * focusHeight;
        if (lockOnTarget != null)
        {
            UpdateLockOnPose(lockOnTarget.position - focusPoint);
        }
        else
        {
            orbitRotation = Quaternion.Euler(pitch, inputYaw, 0f);
            float blend = 1f - Mathf.Exp(-LockOnReleaseSpeed * Time.deltaTime);
            orbitOffset = Vector3.Lerp(orbitOffset, Vector3.back * distance, blend);
        }

        transform.SetPositionAndRotation(focusPoint + orbitRotation * orbitOffset, orbitRotation);
    }

    private void UpdateLockOnPose(Vector3 toEnemy)
    {
        float viewportSlope = (2f * LockOnEnemyViewportY - 1f) * Mathf.Tan(ViewCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float equalDepth = toEnemy.magnitude / (2f * viewportSlope);
        float playerDepth = Mathf.Min(distance, equalDepth * LockOnCloseDepthRatio);
        if (playerDepth <= ViewCamera.nearClipPlane)
        {
            return;
        }

        Vector3 playerInCamera = new Vector3(0f, -viewportSlope * playerDepth, playerDepth);
        Vector3 enemyRay = new Vector3(0f, viewportSlope, 1f).normalized;

        // 敵の画面位置を通る直線上で、両者の実距離と一致する奥行きを求める。
        Vector3 closestPoint = Vector3.Project(playerInCamera, enemyRay);
        float rayDistance = Mathf.Sqrt(Mathf.Max(0f, toEnemy.sqrMagnitude - (playerInCamera - closestPoint).sqrMagnitude));
        Vector3 pairInCamera = closestPoint + enemyRay * rayDistance - playerInCamera;

        float horizontalDistance = new Vector2(toEnemy.x, toEnemy.z).magnitude;
        float yaw = horizontalDistance > 0.001f ? Mathf.Atan2(toEnemy.x, toEnemy.z) * Mathf.Rad2Deg : Yaw;
        float worldElevation = Mathf.Atan2(toEnemy.y, horizontalDistance);
        float cameraElevation = Mathf.Atan2(pairInCamera.y, pairInCamera.z);
        Quaternion framedRotation = Quaternion.Euler((cameraElevation - worldElevation) * Mathf.Rad2Deg, yaw, 0f);

        lockOnFramingTime = Mathf.Min(LockOnFramingDuration, lockOnFramingTime + Time.deltaTime);
        float progress = Mathf.SmoothStep(0f, 1f, lockOnFramingTime / LockOnFramingDuration);
        orbitRotation = Quaternion.Slerp(lockOnStartRotation, framedRotation, progress);
        orbitOffset = Vector3.Lerp(lockOnStartOffset, -playerInCamera, progress);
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
