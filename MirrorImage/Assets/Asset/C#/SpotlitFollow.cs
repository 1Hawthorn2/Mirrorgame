using UnityEngine;

public class SpotlitFollow : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform followObject; // 要跟随改变位置的物体

    [Header("Offset Settings")]
    [SerializeField] private Vector3 initialOffset = Vector3.zero; // 相对于player的初始偏移

    void Update()
    {
        if (player == null || followObject == null) return;

        UpdateFollowObjectPosition();
    }

    private void UpdateFollowObjectPosition()
    {
        // 获取player的位置
        Vector3 playerPos = player.position;

        // 计算followObject的新位置
        Vector3 newPosition = new Vector3(
            playerPos.x + initialOffset.x, // X坐标加上初始偏移的X值
            followObject.position.y,       // Y坐标保持不变
            playerPos.z + initialOffset.z  // Z坐标加上初始偏移的Z值
        );

        // 应用新位置到followObject
        followObject.position = newPosition;
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        if (player == null || followObject == null) return;

        // 绘制玩家位置
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(player.position, 0.2f);

        // 绘制跟随物体位置
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(followObject.position, 0.2f);

        // 绘制偏移关系线
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(player.position, followObject.position);
    }
#endif 
}

