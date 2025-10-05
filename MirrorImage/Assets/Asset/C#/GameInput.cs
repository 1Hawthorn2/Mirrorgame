using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameInput : MonoBehaviour
{
    
    private GameControl gameControl;
    // Start is called before the first frame update
    private void Awake()
    {
        try
        {
            gameControl = new GameControl();
            if (gameControl == null) throw new System.Exception("输入系统初始化失败");
            gameControl.player.Enable();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"输入系统初始化失败: {e.Message}");
            enabled = false; // 禁用脚本
        }
    }
    

    public Vector3 GetMovementDirectionNormalized()
    {
        Vector2 inputVector2 = gameControl.player.Move.ReadValue<Vector2>();

        Vector3 direction = new Vector3(inputVector2.x, 0, inputVector2.y);

        direction = direction.normalized;//单位化 1，0，1-》0.7，0，0.7

        return direction;
    }
}