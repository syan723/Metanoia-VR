using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

public class AnalyticsManager : MonoBehaviour
{

    public TextMeshProUGUI dailySessionsText;
    public TextMeshProUGUI weeklySessionsText;
    public TextMeshProUGUI monthlySessionsText;
    public TextMeshProUGUI totalSessionsText;

    void Start()
    {
        StartCoroutine(GetSessionData("https://metanoiavr.com/app/api/video_sessions"));
    }

    IEnumerator GetSessionData(string url)
    {
        string bearerToken = PlayerPrefs.GetString("token", "");
        if (string.IsNullOrEmpty(bearerToken))
        {
            Debug.LogError("Bearer token not found in PlayerPrefs");
            yield break;
        }

        // Create a WWW request with the Authorization header
        WWW newUrl = new WWW(url, null, new Dictionary<string, string>
    {
        { "Authorization", "Bearer " + bearerToken }
    });

        // Wait for the request to complete
        yield return newUrl;

        // Check for errors
        if (string.IsNullOrEmpty(newUrl.error))
        {
            string jsonResponse = newUrl.text;
            Debug.Log("Response: " + jsonResponse);
            SessionData sessionData = JsonUtility.FromJson<SessionData>(jsonResponse);
            UpdateSessionTexts(sessionData);
        }
        else
        {
            Debug.LogError("Request failed: " + newUrl.error);
            Debug.LogError("Response: " + newUrl.text);
        }
    }
    void UpdateSessionTexts(SessionData sessionData)
    {
        dailySessionsText.text = sessionData.daily_sessions.ToString();
        weeklySessionsText.text = sessionData.weekly_sessions.ToString();
        monthlySessionsText.text = sessionData.monthly_sessions.ToString();
        totalSessionsText.text = sessionData.total_sessions.ToString();
    }

    [System.Serializable]
    public class SessionData
    {
        public int daily_sessions;
        public int weekly_sessions;
        public int monthly_sessions;
        public int total_sessions;
    }



}