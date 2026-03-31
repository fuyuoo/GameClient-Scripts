namespace GameFramework.Logic
{
    /// <summary>
    /// todo 用法不对，待优化
    /// </summary>
    public interface IPooled
    {
        void OnSpawn();    // 出池时回调（重置状态）
        void OnDespawn();  // 回池时回调（清理状态）
    }
}