using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//在开始界面做一个连接服务器的按钮，点击按钮后，将用户名输入框设为不可输入，然后调用GameCilen的ConnectToserver方法连接服务器
public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    public GameObject startMenu;
    public InputField usernameField;
    void Start()
    {
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(() => {
                Debug.Log("按钮被点击了！");
            });
        }
        else
        {
            Debug.LogError("没有找到Button组件！");
        }
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Debug.Log("Instance already exists, destroying object!");
            Destroy(this);
        }
    }
    public void ConnectToServer()
    {
        startMenu.SetActive(false);
        usernameField.interactable = false;
        GameCilen.instance.ConnectToserver();
    }
}