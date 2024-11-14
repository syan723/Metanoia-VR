using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Meta.Voice.Samples.TTSVoices;
public class MenuManager : MonoBehaviour
{
    public static MenuManager singleton;
    public int sessionIndex;
    public bool sitting; 

    public float timeLeft;
    public bool timerOn;
    public TMP_Text timerText;

    public GameObject character;
    public GameObject character2;

    public GameObject firstLoginSessionPanel;
    public GameObject gamePanel;
    public GameObject loginUi;
    public GameObject namePanel;
    public TMP_Dropdown dropdown;
    public GameObject uiparent;
    public TTSSpeakerInput tts;
    public TMP_InputField nameInput;
    public TMP_Dropdown langDropdown;
    public string[] helloTexts;
    public string[] langTexts;
    private void Awake()
    {
        singleton = this;
        
        
    }

    private void Start()
    {
        //if (PlayerPrefs.HasKey("MenuOrientation"))
        //{
        //    dropdown.value = PlayerPrefs.GetInt("MenuOrientation");
        //    ChangeUiPos();
        //}
        character2.GetComponent<Animator>().speed = 0.7f;
    }

    public void SetSessionIndex(int index)
    {
        sessionIndex = index;
        
        //SceneManager.LoadScene(1);
    }

    public void ChkAndLoad(bool sit)
    {
        sitting = sit;
        SceneManager.LoadScene(1);
    }
    private void Update()
    {
        if (timerOn)
        {
            if (timeLeft > 0)
            {
                timeLeft -= Time.deltaTime;
                UpdateTimer(timeLeft);
            }
        }
        if(timeLeft <= 0  && timerOn)
        {
            timerOn = false;
            firstLoginSessionPanel.SetActive(false);
            gamePanel.SetActive(true);
            character2.SetActive(false);
        }
    }
    void UpdateTimer(float currentTime)
    {
        currentTime += 1;

        float minutes = Mathf.FloorToInt(currentTime / 60);
        float seconds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = string.Format("{0:00} : {1:00}", minutes,seconds);
    }

    public void AfterLogin()
    {
        //tts._input.text = "Welcome To Metanoia!, Please Provide Your Name,";
        //tts.SpeakClick();
        //StartCoroutine(startSession());
        gamePanel.SetActive(false);
        loginUi.SetActive(false);
        namePanel.SetActive(true);

        //FirstLoginSessionPanel.SetActive(true);
        //Character.GetComponent<AudioSource>().PlayOneShot(Resources.Load<AudioClip>("Welcome"));

    }

    public IEnumerator startSession()
    {
        yield return new WaitForSeconds(1.5f);
        character.SetActive(true);
        yield return new WaitForSeconds(4);
        character.SetActive(false);
        //timerOn = true;
    }

    public void Skip()
    {
        timeLeft = 0;
    }
    [ContextMenu("LoadScene 0")]
    public void loadSceneFromInspector()
    {
        sessionIndex = 0;
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }
    public void NameSaveAndMove()
    {
        namePanel.SetActive(false);
        PlayerPrefs.SetString("PlayerName", nameInput.text);
        PlayerPrefs.SetString("Language", langDropdown.options[langDropdown.value].text);
        Debug.Log("Language selected : " + langDropdown.options[langDropdown.value].text);
        langDropdown.options[langDropdown.value].ToString();
        PlayerPrefs.Save();
        StartCoroutine(afterNameSelection());
        
    }

    public IEnumerator afterNameSelection()
    {
        //tts._input.text = "Hi " + PlayerPrefs.GetString("PlayerName") + "!, Before Starting the Session lets perform Ten Minutes of breathing Exercise.";
        for(int i = 0; i < langTexts.Length; i++)
        {
            if (i == langDropdown.value)
            {
                tts._input.text = helloTexts[i] + PlayerPrefs.GetString("PlayerName") + langTexts[i];
            }

        }
        tts.SpeakClick();
        yield return new WaitForSeconds(1f);
        character.SetActive(true);

    }

    public void finishspeaking()
    {
  
        character.SetActive(false);
      
        firstLoginSessionPanel.SetActive(true);
        timerOn = true;
        character2.SetActive(true);
    }
    public void setAnimation(int val)
    {
        character.GetComponent<Animator>().SetInteger("Val", val);
    }



    //public void dropDownValChange()
    //{
    //    PlayerPrefs.SetInt("MenuOrientation", dropdown.value);
    //    PlayerPrefs.Save();
    //    ChangeUiPos();

    //}

    //public void ChangeUiPos()
    //{
    //    RectTransform rectTransform = uiparent.GetComponent<RectTransform>();
    //    Vector2 newPosition = rectTransform.anchoredPosition;
    //    if (PlayerPrefs.GetInt("MenuOrientation") == 0)
    //    {
            
    //        newPosition.x = -4f;
    //        rectTransform.anchoredPosition = newPosition;
    //    }
    //    else if(PlayerPrefs.GetInt("MenuOrientation") == 1)
    //    {
    //        newPosition.x = -5f;
    //        rectTransform.anchoredPosition = newPosition;
    //    }
    //}
    

}
