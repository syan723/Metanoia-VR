using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using System.Collections;
using UnityEngine.InputSystem;
using System;
using Meta.Voice.Samples.TTSVoices;
using UnityEngine.Networking;
using System.Collections;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject sphere;
    public RenderTexture[] rT;
    public GameObject[] videos;
    public string sessionName;
    public GameObject structure;
    public VideoPlayer videoPlayer;
    private bool videoPlayed;

    public GameObject qnUi;
    public GameObject roof;
    public GameObject floor;

    public Material qnaSkybox;

    public GameObject character;
    private bool skyboxRotated = false;
    public GameObject uiParent;
    public XRIDefaultInputActions action;
    public GameObject menu;
    public TTSSpeakerInput tts;
    public string[] languages;
    public string[] engTexts;
    public string[] frenchTexts;
    public string[] arabicTexts;
    public string[] chineseTexts;
    public string[] spanishTexts;
    public string[] italianTexts;
    public string[] japaneseTexts;
    public string[] Texts = { "","","",""};
    public int qnIndex = 0;

    private void Awake()
    {
        instance = this;
        action = new();
        action.Enable();
        action.XRIRightHand.B.started += _ => Funct();

    }
    

    private void Funct()
    {
        SceneManager.LoadScene(0);
    }

    private void Start()
    {

        //videoPlayer.url = VideosManager.singleton.sessionLink;
        //videoPlayer.Play();
        Debug.LogError(PlayerPrefs.GetString("Language"));
        //roof.SetActive(false);
        //floor.SetActive(false);

        //if (MenuManager.singleton.sessionIndex == 0)
        //{
        //    sessionName = "Session 0";
        //}
        //else if (MenuManager.singleton.sessionIndex == 1)
        //{
        //    sessionName = "Session 1";
        //}
        //else if (MenuManager.singleton.sessionIndex == 2)
        //{
        //    sessionName = "Session 2";
        //}
        //else if (MenuManager.singleton.sessionIndex == 3)
        //{
        //    sessionName = "Session 3";
        //}

        videoPlayer.loopPointReached += OnVideoFinished;

        videoPlayed = true;


        //if (MenuManager.singleton.sitting == false)
        //{
        //    roof.SetActive(false);
        //    Debug.LogError("Lying...");

        //    sphere.transform.eulerAngles = new Vector3(0, 0, 90);
        //}

        if (PlayerPrefs.GetString("Language") == languages[0])
        {
            for(int i = 0; i <Texts.Length; i++)
            {
                Texts[i] = engTexts[i];
            }
        }
        else if (PlayerPrefs.GetString("Language") == languages[1])
        {
            for (int i = 0; i < Texts.Length; i++)
            {
                Texts[i] = frenchTexts[i];
            }
        }
        else if (PlayerPrefs.GetString("Language") == languages[2])
        {
            for (int i = 0; i < Texts.Length; i++)
            {
                Texts[i] = arabicTexts[i];
            }
        }
        else if (PlayerPrefs.GetString("Language") == languages[3])
        {
            for (int i = 0; i < Texts.Length; i++)
            {
                Texts[i] = chineseTexts[i];
            }
        }
        else if (PlayerPrefs.GetString("Language") == languages[4])
        {
            for (int i = 0; i < Texts.Length; i++)
            {
                Texts[i] = spanishTexts[i];
            }
        }
        else if (PlayerPrefs.GetString("Language") == languages[5])
        {
            for (int i = 0; i < Texts.Length; i++)
            {
                Texts[i] = italianTexts[i];
            }
        }
        else if (PlayerPrefs.GetString("Language") == languages[6])
        {
            for (int i = 0; i < Texts.Length; i++)
            {
                Texts[i] = japaneseTexts[i];
                Debug.LogError("fefewf");
            }
        }
        StartCoroutine(SendVideoRunningRequest(PlayerPrefs.GetInt("CurrentVideoId")));
    }
    void OnVideoFinished(VideoPlayer vp)
    {
        if (videoPlayed)
        {
            Debug.Log("On video Finish");
            qnUi.SetActive(true);
            character.SetActive(true);
            StartCoroutine(SendVideoCompletedRequest(PlayerPrefs.GetInt("CurrentVideoId")));
            Destroy(menu);
            Destroy(videoPlayer);
            menu.SetActive(false);
            CheckQnIndex();
            RenderSettings.skybox = qnaSkybox;
            sphere.GetComponent<MeshRenderer>().material = qnaSkybox;
            videoPlayed = false;
            structure.SetActive(true);
            roof.SetActive(true);
            floor.SetActive(true);
            //if (MenuManager.singleton.sitting == true)
            //{
            //    roof.SetActive(true);
            //    floor.SetActive(true);
            //}
            //else
            //{
            //    floor.SetActive(true);
            //}

        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void StartQuestion(string QnVoice)
    {
        
        character.GetComponent<AudioSource>().Stop();
        character.GetComponent<AudioSource>().clip = (Resources.Load<AudioClip>(QnVoice));
        character.GetComponent<AudioSource>().Play();
        character.GetComponent<Animator>().Play("new Anim Of Girl");
    }


    public void makeEnd()
    {
        Debug.LogError("Make End");
        Destroy(menu);
        Destroy(videoPlayer);
        videoPlayer.Stop();
        qnUi.SetActive(true);
        character.SetActive(true);
        StartCoroutine(SendVideoCompletedRequest(PlayerPrefs.GetInt("CurrentVideoId")));
        CheckQnIndex();
        RenderSettings.skybox = qnaSkybox;
        sphere.GetComponent<MeshRenderer>().material = qnaSkybox;
        videoPlayed = false;
        menu.SetActive(false);
        structure.SetActive(true);
        roof.SetActive(true);
        floor.SetActive(true);
        //if (MenuManager.singleton.sitting == true)
        //{
        //    roof.SetActive(true);
        //    floor.SetActive(true);
        //}
        //else
        //{
        //    floor.SetActive(true);
        //}

    }

    public void CheckQnIndex()
    {
        qnIndex++;

        if (qnIndex == 1)
        {
            qn1();
        }
        else if (qnIndex == 2)
        {
            qn2();
        }
        else if (qnIndex == 3)
        {
            qn3();
        }
        else if (qnIndex == 4)
        {
            AtEnd();
        }

    }


    public void qn1()
    {
        tts.StopClick();
        tts._input.text = Texts[0];
        tts.SpeakClick();
    }
    public void qn2()
    {
        tts.StopClick();
        tts._input.text = Texts[1];
        tts.SpeakClick();
    }
    public void qn3()
    {
        tts.StopClick();
        tts._input.text = Texts[2];
        tts.SpeakClick();
    }
    public void AtEnd()
    {
        tts.StopClick();
        tts._input.text = Texts[3];
        tts.SpeakClick();
    }

    public void PauseVideo()
    {
        videoPlayer.Pause();
    }
    public void UnPauseVideo()
    {
        videoPlayer.Play();
    }

    public void setMenuVisibility(bool visibility)
    {
        menu.SetActive(visibility);
    }

   public void SetAnimation(int Val)
    {
        character.GetComponent<Animator>().SetInteger("Val", Val);
        //Debug.LogError("Updated : Val" + Val);
    }

    [ContextMenu("Check tts")]
    public void ttscheck()
    {
        tts._input.text = "Hello Nouman Khalid.Hello Nouman Khalid.Hello Nouman Khalid.";
        tts.SpeakClick();
    }

    private void Update()
    {
        //Debug.Log("is Playing" + videoPlayer.isPlaying);
        //Debug.Log("is paused" + videoPlayer.isPaused);


    }

    [ContextMenu("Playvideo")]
    public void Playvideo()
    {
        videoPlayer.Play();
    }
    IEnumerator SendVideoRunningRequest(int videoId)
    {
        // Create a JSON object with the video ID
        string jsonData = JsonUtility.ToJson(new { video_id = videoId });

        // Create UnityWebRequest
        using (UnityWebRequest webRequest = new UnityWebRequest("https://metanoiavr.com/app/api/video_running", "POST"))
        {
            // Convert JSON to byte array
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");

            // Send the request
            yield return webRequest.SendWebRequest();

            // Handle response
            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Video running request sent successfully.");
            }
            else
            {
                Debug.LogError($"Error sending video running request: {webRequest.error}");
            }
        }
    }

    IEnumerator SendVideoCompletedRequest(int videoId)
    {
        // Create a JSON object with the video ID
        string jsonData = JsonUtility.ToJson(new { video_id = videoId });

        // Create UnityWebRequest
        using (UnityWebRequest webRequest = new UnityWebRequest("https://metanoiavr.com/app/api/video_completed", "POST"))
        {
            // Convert JSON to byte array
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");

            // Send the request
            yield return webRequest.SendWebRequest();

            // Handle response
            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Video Completed request sent successfully.");
            }
            else
            {
                Debug.LogError($"Error completed video running request: {webRequest.error}");
            }
        }
    }

}

