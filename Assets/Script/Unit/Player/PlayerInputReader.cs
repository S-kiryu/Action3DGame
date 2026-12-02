using UnityEngine;

/// <summary>
/// プレイヤーの入力を感知するクラス
/// </summary>
public class PlayerInputReader : MonoBehaviour
{
    /// <summary>
    /// 移動の入力を読み取る
    /// </summary>
    /// <returns>入力の値</returns>
    public Vector2 ReadMove()
    {
        return new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );
    }
}