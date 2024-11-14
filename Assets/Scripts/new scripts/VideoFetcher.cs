using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Video;
public class VideoFetcher : MonoBehaviour
{
    [Header("Video URL from API")]
    public string videoUrl;

    private string apiUrl = "https://vr.evolvsolution.com/api/vr-videos/";
    public VideoPlayer vp;

    void Start()
    {
        StartCoroutine(FetchVideoUrl());
        
    }

    IEnumerator FetchVideoUrl()
    {
        // Get the bearer token from PlayerPrefs
        string token = PlayerPrefs.GetString("token");

        if (string.IsNullOrEmpty(token))
        {
            Debug.LogError("Token not found in PlayerPrefs.");
            yield break;
        }

        // Create a new UnityWebRequest with the API URL
        UnityWebRequest request = new UnityWebRequest(apiUrl, "GET");
        request.downloadHandler = new DownloadHandlerBuffer();

        // Add Authorization Header with Bearer token
        request.SetRequestHeader("Authorization", "Bearer " + token);

        // Send the request and wait for a response
        yield return request.SendWebRequest();

        // Handle response
        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Error: " + request.error);
        }
        else
        {
            // Parse the JSON response
            string jsonResponse = request.downloadHandler.text;
            VideoResponse response = JsonUtility.FromJson<VideoResponse>(jsonResponse);

            // Extract the video URL
            videoUrl = response.data.video_url;
            vp.url = videoUrl;
            vp.Play();
            Debug.Log("Video URL: " + videoUrl);

            // Optionally, do something with the video URL, e.g., play it or display it
        }
    }

    // Classes to match the JSON structure
    [System.Serializable]
    public class VideoResponse
    {
        public Data data;
    }

    [System.Serializable]
    public class Data
    {
        public string video_url;
    }
}
