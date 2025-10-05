using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ChangePlayer : MonoBehaviour
{
    //获取UI
    private UIDocument uiDocument;
    private Button button;
    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
        button = uiDocument.rootVisualElement.Q<Button>("NextCharacter")as Button;
        button.RegisterCallback<ClickEvent>(OnButtonClick);
    }

    // 当前显示的玩家对象
    [SerializeField]public GameObject currentPlayer;
    // 要切换到的玩家对象
    [SerializeField] public GameObject targetPlayer;
    // Anim控制器组件
    [SerializeField] private Animator characterAnimator;
    private void OnDisable()
    {
        button.UnregisterCallback<ClickEvent>(OnButtonClick);
    }

    // 这个方法将被绑定到UI按钮的点击事件
    public void OnButtonClick(ClickEvent clickEvent)
    {
        Debug.Log("切换到目标玩家");
        // 隐藏当前玩家
        if (currentPlayer != null)
        {
            currentPlayer.SetActive(false);
        }

        // 显示目标玩家
        if (targetPlayer != null)
        {
            targetPlayer.SetActive(true);

            characterAnimator = targetPlayer.GetComponent<Animator>();
            if (characterAnimator != null)
            {
                // 播放"Dwarf Idle"动画
                characterAnimator.Play("Dwarf Idle");

            }
            else
            {
                Debug.LogWarning("没找到动画组件");
            }
        }
    }
}
