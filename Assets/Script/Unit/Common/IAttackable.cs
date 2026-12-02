/// <summary>
/// 攻撃をするオブジェクトが実装するインターフェース。
/// </summary>
public interface IAttackable
{
    void Attack(IHealth target);
}
