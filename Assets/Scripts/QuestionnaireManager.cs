using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class QuestionnaireManager : MonoBehaviour
{
    // Public methods to be called by buttons
    public void OnQuestion1ButtonClicked(string option)
    {
        string[] options = { option };
        StartCoroutine(PostQuestion("How Do You Feel ?", options));
    }

    public void OnQuestion2ButtonClicked(string option)
    {
        string[] options = { option };
        StartCoroutine(PostQuestion("What did You Appreciate Most about The Session ?", options));
    }

    public void OnQuestion3ButtonClicked(string option)
    {
        string[] options = { option };
        StartCoroutine(PostQuestion("What Did You Like The Least ?", options));
    }

    IEnumerator PostQuestion(string question, string[] options)
    {
        string url = "https://metanoiavr.com/app/api/increment_option";
        string bearerToken = PlayerPrefs.GetString("token", "");
        if (string.IsNullOrEmpty(bearerToken))
        {
            Debug.LogError("Bearer token not found in PlayerPrefs");
            yield break;
        }

        QuestionData questionData = new QuestionData
        {
            question = question,
            options = options
        };

        string jsonData = JsonUtility.ToJson(questionData);
        UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + bearerToken);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string jsonResponse = request.downloadHandler.text;
            Debug.Log("Response: " + jsonResponse);
        }
        else
        {
            Debug.LogError("Request failed: " + request.error);
            Debug.LogError("Response: " + request.downloadHandler.text);
        }
    }

    [System.Serializable]
    public class QuestionData
    {
        public string question;
        public string[] options;
    }
}
