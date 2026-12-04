using UnityEngine;

/// <summary>
/// プレイヤーの入力を感知するクラス
/// </summary>
public class PlayerInputReader : MonoBehaviour
{
    /// <summary>
    /// 移動のボタン
    /// </summary>
    /// <returns>入力の値</returns>
    public Vector2 ReadMove()
    {
        return new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );
    }

    /// <summary>
    /// 攻撃するボタン
    /// </summary>
    /// <returns></returns>

    public bool ReadAttackPressed()
    {
        return Input.GetButtonDown("Fire1");
    }

    public bool ReadLockOnPressed()
    {
        return Input.GetMouseButtonDown(2);
    }

    /// <summary>
    /// ダッシュボタン
    /// </summary>
    /// <returns></returns>
    public bool ReadSprintHeld()
    {
        return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    }

    /// <summary>
    /// どこを向いているのかを確認する
    /// </summary>
    /// <returns></returns>
    public Vector2 ReadLook()
    {
        return new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
    }

    public bool ReadCursorReleasePressed()
    {
        return Input.GetKeyDown(KeyCode.Escape);
    }

    public bool ReadCursorCapturePressed()
    {
        return Input.GetMouseButtonDown(0);
    }
}
