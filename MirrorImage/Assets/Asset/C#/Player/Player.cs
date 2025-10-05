using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    // player做成单例模式
    public static Player Instance { get; private set; }

    [SerializeField] private float movespeed = 7f;
    [SerializeField] private float rotateSpeed = 10f; // 控制旋转速度
    [SerializeField] private GameInput gameInput;
    [SerializeField] private LayerMask counterLayerMask;

    private bool isWalking = false;

    public void Awake()
    {
        Instance = this;
    }

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        // 检测前方是否有物体阻挡
        CheckForObstacles();
    }

    // 物理移动
    private void FixedUpdate()
    {
        // 角色移动
        HandleMovement();
    }

    public bool IsWalking
    {
        get
        {
            return isWalking;
        }
    }

    private void HandleMovement()
    {
        // 右返回一左返回-1控制x轴
        Vector3 direction = gameInput.GetMovementDirectionNormalized();

        // 控制移动
        isWalking = direction != Vector3.zero;

        // 如果玩家没有被阻挡，则移动
        if (!isBlocked)
        {
            transform.position += direction * Time.deltaTime * movespeed;
        }

        // 控制朝向,让朝向直接=移动的方向
        if (direction != Vector3.zero)
        {
            transform.forward = Vector3.Slerp(transform.forward, direction, Time.deltaTime * rotateSpeed);
            transform.forward = direction;
        }
    }

    private bool isBlocked = false;

    private void CheckForObstacles()
    {
        isBlocked = false;

        // 创建一个射线从玩家的位置向前方发射
        Vector3 rayDirection = transform.forward;
        Ray ray = new Ray(transform.position, rayDirection);

        // 检测射线是否击中counterLayerMask层级下的对象
        if (Physics.Raycast(ray, out RaycastHit hit, 1f, counterLayerMask))
        {
            isBlocked = true;
        }
    }
    public Vector3 GetPlayerPosition()
    {
        return transform.position;
    }
}

