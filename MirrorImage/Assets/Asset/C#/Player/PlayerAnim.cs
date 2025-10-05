using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField]private CharacterController controller;
    [SerializeField]private GameInput gameInput;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        gameInput = GetComponent<GameInput>();

        // 自动绑定Animator组件（如果序列化字段为空）
        if (animator == null) animator = GetComponent<Animator>();

        // 检查必要的组件
        if (gameInput == null)
        {
            Debug.LogError("PlayerAnim: 缺少GameInput组件！");
            enabled = false;
            return;
        }
    }

    void Update()
    {
        // 使用输入方向而不是实际移动速度
        Vector3 moveDirection = gameInput.GetMovementDirectionNormalized();
        float speed = moveDirection.magnitude;

        animator.SetFloat("Speed", speed);
    }

    void OnAnimatorMove()
    {
        if (animator.applyRootMotion)
        {
            animator.ApplyBuiltinRootMotion();
        }
    }
}


