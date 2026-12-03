using UnityEngine;

// 由房屋触发器统一报告僵尸进屋，供普通奶僵、护甲变体和奶粉共用。
public class HouseEntry : MonoBehaviour
{
    // other 是刚进入房屋的碰撞体。只处理仍启用且标记为 Zombie 的碰撞体。
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isActiveAndEnabled && other.CompareTag("Zombie"))
            GameManager.Instance.GameEndFail();
    }
}
