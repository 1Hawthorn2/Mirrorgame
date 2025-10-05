using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
public class BeginPlay : MonoBehaviour
{
    private UIDocument uiDocument;
    private Button startButton;
    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
        startButton = uiDocument.rootVisualElement.Q<Button>("BeginPlay");
        startButton.RegisterCallback<ClickEvent>(OnStartButtonClick);
       
    }
    private void OnStartButtonClick(ClickEvent evt)
    {
        SceneManager.LoadScene("SampleScene");
    }
}
