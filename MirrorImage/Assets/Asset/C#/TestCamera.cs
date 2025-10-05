using UnityEngine;

public class TestCameraController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float rectWidth = 0.5f; // 占据屏幕宽度的50%
    [SerializeField] private float rectHeight = 1.0f; // 占据屏幕高度的100%
    [SerializeField] private float rectX = 0.5f; // 从屏幕的X位置0.5开始
    [SerializeField] private float rectY = 0.0f; // 从屏幕的Y位置0开始

    void Start()
    {
        Camera cameraComponent = GetComponent<Camera>();
        if (cameraComponent != null)
        {
            cameraComponent.rect = new Rect(rectX, rectY, rectWidth, rectHeight);
        }
    }
}

