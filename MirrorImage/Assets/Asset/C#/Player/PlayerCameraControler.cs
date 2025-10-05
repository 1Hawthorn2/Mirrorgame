using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField]private Transform player; // 玩家位置
    private Vector3 offsetPosition; // 位置偏移

    public float scrollSpeed = 10; // 视野远近变化的速度

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // 查找对象
        offsetPosition = transform.position - player.position; // 计算位置偏移量
    }

    void Update()
    {
        transform.position = offsetPosition + player.position; // 更新相机位置
        Scroll();
    }

    void Scroll() // 鼠标滑轮拉近拉远视野
    {
        float distance = offsetPosition.magnitude; // 把偏移向量的模长赋值
        distance -= Input.GetAxis("Mouse ScrollWheel") * scrollSpeed;
        distance = Mathf.Clamp(distance, 2, 20); // 限制镜头缩放最远以及最近距离
        offsetPosition = offsetPosition.normalized * distance; // 更新偏移向量
    }
}





