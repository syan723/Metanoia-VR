using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

public class QuestionFetcher : MonoBehaviour
{
    private string apiUrl = "https://metanoiavr.com/app/api/question_get";
    private string bearerToken;

    void Start()
    {
        bearerToken = PlayerPrefs.GetString("token");
        StartCoroutine(FetchQuestions());
    }

    IEnumerator FetchQuestions()
    {
        using (UnityWebRequest request = new UnityWebRequest(apiUrl, "GET"))
        {
            request.downloadHandler = new DownloadHandlerBuffer();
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

                foreach (Question question in questions)
                {
                    Debug.Log($"Question: {question.question}");
                    Debug.Log($"Option 1 Count: {question.option_1}");
                    Debug.Log($"Option 2 Count: {question.option_2}");
                    Debug.Log($"Option 3 Count: {question.option_3}");
                    Debug.Log($"Option 4 Count: {question.option_4}");
                }
            }
        }
    }
}

//[System.Serializable]
//public class Question
//{
//    public int id;
//    public string question;
//    public List<string> option;
//    public int option_1;
//    public int option_2;
//    public int option_3;
//    public int option_4;
//    public string created_at;
//    public string updated_at;
//}
