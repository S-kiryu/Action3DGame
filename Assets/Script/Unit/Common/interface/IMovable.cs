using UnityEngine;

/// <summary>
/// 移動をするオブジェクトが実装するインターフェース。
/// </summary>
public interface IMovable
{
    void Move(Vector3 direction);
}
