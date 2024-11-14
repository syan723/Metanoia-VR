using System.Collections;
using System.Collections.Generic;
//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{

    public GameObject loginPanel;
    public GameObject gamePanel;
    public GameObject disabledPanel;
    public static UiManager instance;

    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        
      // clearUi();
    }
    public void openLoginPanel()
    {
        loginPanel.SetActive(true);
        
    }
    public void openGamePanel()
    {
        gamePanel.SetActive(true);
    }
    public void clearUi()
    {
        loginPanel.SetActive(false);
        gamePanel.SetActive(false);
    }
    [ContextMenu("open Game")]
    public void OpenGame()
    {
        SceneManager.LoadScene(1);
    }
    public void accountDisabled()
    {
        clearUi();
        disabledPanel.SetActive(true);
    }
}
