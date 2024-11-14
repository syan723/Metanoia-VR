using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using Newtonsoft.Json;

public class DonutGraph : MonoBehaviour
{
    public static DonutGraph singleton;
    public Image blueImage;
    public Image greenImage;
    public Image yellowImage;
    public Image redImage;

    public Text blueProgress;
    public Text greenProgress;
    public Text yellowProgress;
    public Text redProgress;

    public int qn_id; // The question ID to fetch from the API

    private string apiUrl = "https://vr.evolvsolution.com/api/question_get";
    private string bearerToken;

    private Image[] images;
    private Text[] progressTexts;
    private int[] fillValues = new int[4]; // Use int array for integer values

    private void Awake()
    {
        singleton = this;
    }

    void Start()
    {
        bearerToken = PlayerPrefs.GetString("token");

        // Initialize arrays
        images = new Image[] { blueImage, greenImage, yellowImage, redImage };
        progressTexts = new Text[] { blueProgress, greenProgress, yellowProgress, redProgress };

        // Fetch initial data from API
        StartCoroutine(FetchAPIData());
    }

    void Update()
    {
        // Update each slider's fill amount based on integer values
        for (int i = 0; i < images.Length; i++)
        {
            images[i].fillAmount = (float)fillValues[i] / 10f; // Assuming max value of 10 for display purposes

            if (progressTexts[i])
            {
                progressTexts[i].text = fillValues[i].ToString();
            }
        }
    }

    IEnumerator FetchAPIData()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(apiUrl))
        {
            request.SetRequestHeader("Authorization", "Bearer " + bearerToken);

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                string jsonResponse = request.downloadHandler.text;
                List<Question> questions = JsonConvert.DeserializeObject<List<Question>>(jsonResponse);

                Question targetQuestion = questions.Find(q => q.id == qn_id);

                if (targetQuestion != null)
                {
                    fillValues[0] = targetQuestion.option_1;
                    fillValues[1] = targetQuestion.option_2;
                    fillValues[2] = targetQuestion.option_3;
                    fillValues[3] = targetQuestion.option_4;

                    UpdateUI();
                }
                else
                {
                    Debug.LogWarning($"Question with ID {qn_id} not found.");
                }
            }
        }
    }

    private void UpdateUI()
    {
        // Update each slider's fill amount based on integer values
        for (int i = 0; i < images.Length; i++)
        {
            images[i].fillAmount = (float)fillValues[i] / 10f; // Assuming max value of 10 for display purposes

            if (progressTexts[i])
            {
                progressTexts[i].text = fillValues[i].ToString();
            }
        }
    }
}

[System.Serializable]
public class Question
{
    public int id;
    public string question;
    public List<string> option;
    public int option_1;
    public int option_2;
    public int option_3;
    public int option_4;
    public string created_at;
    public string updated_at;
}
