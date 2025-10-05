using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CharacterSelectionUI : MonoBehaviour
{
    //变量
    private UIDocument uiDocument;
    private VisualElement rootVisualElement;
    private Button NextCharacter;
    private Button PrevCharacter;
    private Label characterNameLabel;
    private VisualElement characterViewport;

    void Start()
    {
        uiDocument = GetComponent<UIDocument>();
        rootVisualElement = uiDocument.rootVisualElement;
        //查找UI
        characterNameLabel=rootVisualElement.Q<Label>("characterNameLabel");
        NextCharacter = rootVisualElement.Q<Button>("btn_start");
        PrevCharacter = rootVisualElement.Q<Button>("btn_back");
        characterViewport = rootVisualElement.Q<VisualElement>("characterViewport");
        //事件
        NextCharacter.clicked += OnNextCharacter;
        PrevCharacter.clicked += OnPrevCharacter;
        
    
    }
    void OnNextCharacter()
    {
        Debug.Log("切换到下一个角色");
        //+角色切换逻辑
        UpdateCharacterDisplay();
    }
    void OnPrevCharacter()
    {
        Debug.Log("切换到上一个角色");
        //+角色切换逻辑
        UpdateCharacterDisplay();
    }

    void UpdateCharacterDisplay()
    {
        //UI更新

    }
    //清理
    void OnDestroy()
    {
        NextCharacter.clicked -= OnNextCharacter;
        PrevCharacter.clicked -= OnPrevCharacter;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
