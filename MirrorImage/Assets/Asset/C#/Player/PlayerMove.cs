using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("障碍检测")]
    [SerializeField] private float raycastDistance = 2.0f;
    [SerializeField] private LayerMask obstructionLayerMask;

    [SerializeField]private CharacterController playerController;

    void Start()
    {
        playerController = GetComponent<CharacterController>();
    }

    public bool CanMove(Vector3 direction)
    {
        // 检测前方是否有障碍物
        return !Physics.Raycast(
            transform.position,
            direction,
            raycastDistance,
            obstructionLayerMask
        );
    }

    // 可视化调试射线
    void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            Gizmos.color = Color.red;
            Vector3 direction = GetComponent<GameInput>().GetMovementDirectionNormalized();
            Gizmos.DrawRay(transform.position, direction * raycastDistance);
        }
    }
}






