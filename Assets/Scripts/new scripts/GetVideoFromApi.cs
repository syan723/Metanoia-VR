using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Video;
using System.Collections;
using TMPro;
public class GetVideoFromApi : MonoBehaviour
{
    public VideoPlayer videoPlayer; // Assign this in the Inspector
    private string apiUrl = "https://metanoiavr.com/app/api/vr-videos/";
    private string bearerToken;
    public string currentVideoUrl = null; // To track the current playing video URL
    public GameObject structure;
    public Material skybox;
    public Material videoSkybox;
    public GameObject sphere;
    public TMP_Text errorMessage;
    public GameObject playVideoText;
    
    void Start()
    {
        structure.SetActive(true);
        RenderSettings.skybox = skybox;
        sphere.GetComponent<MeshRenderer>().material = skybox;
        bearerToken = PlayerPrefs.GetString("token", "");

        // Initial video data fetch
        if (!string.IsNullOrEmpty(bearerToken))
        {
            StartCoroutine(GetVideoData());
        }
        else
        {
            Debug.LogError("Bearer token not found in PlayerPrefs.");
        }
    }

    void Update()
    {
        // Continuously check if video URL needs updating
        if (!string.IsNullOrEmpty(bearerToken))
        {
            StartCoroutine(GetVideoData());
          
        }
    }

    IEnumerator GetVideoData()
    {
        UnityWebRequest request = new UnityWebRequest(apiUrl, "GET");
        request.SetRequestHeader("Authorization", "Bearer " + bearerToken);
        request.downloadHandler = new DownloadHandlerBuffer();

        // Send the request
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            // Parse the JSON response
            string jsonResponse = request.downloadHandler.text;
            VideoResponse videoResponse = JsonUtility.FromJson<VideoResponse>(jsonResponse);

            if (videoResponse != null && videoResponse.data != null)
            {
                string fetchedVideoUrl = videoResponse.data.video_url;

                if (!string.IsNullOrEmpty(fetchedVideoUrl))
                {
                    // If there's no video currently playing or the URL is null, play the new one
                    if (string.IsNullOrEmpty(currentVideoUrl))
                    {
                        playVideoText.SetActive(false);
                        currentVideoUrl = fetchedVideoUrl;
                        PlayerPrefs.SetString("video_url", currentVideoUrl);
                        PlayerPrefs.Save();
                        RenderSettings.skybox = videoSkybox;
                        sphere.GetComponent<MeshRenderer>().material = videoSkybox;
                        structure.SetActive(false);
                        PlayVideo(currentVideoUrl); // Play the new video
                    }
                    else if (currentVideoUrl != fetchedVideoUrl)
                    {
                        playVideoText.SetActive(false);
                        // If a different URL is fetched, update and play the new one
                        currentVideoUrl = fetchedVideoUrl;
                        PlayerPrefs.SetString("video_url", currentVideoUrl);
                        PlayerPrefs.Save();
                        RenderSettings.skybox = videoSkybox;
                        sphere.GetComponent<MeshRenderer>().material = videoSkybox;
                        structure.SetActive(false);
                        PlayVideo(currentVideoUrl); // Play the new video
                    }
                }
                else
                {
                    // If the video_url is null, stop the video and clear current URL
                    if (!string.IsNullOrEmpty(currentVideoUrl))
                    {
                        structure.SetActive(true);
                        RenderSettings.skybox = skybox;
                        sphere.GetComponent<MeshRenderer>().material = skybox;
                        StopVideo();
                        currentVideoUrl = null; // Clear stored URL
                        PlayerPrefs.DeleteKey("video_url");
                        Debug.LogError("null url");
                    }
                }
            }
        }
        else
        {
            yield return new WaitForSeconds(5.0f);
            errorMessage.text = request.error + " with Dashboard. Dashboard is not reachable.";
            Debug.LogError("Error fetching video data: " + request.error);
        }
    }

    void PlayVideo(string url)
    {
        // Play the video from the given URL
        videoPlayer.url = url;
        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += (VideoPlayer vp) => {
            vp.Play();
        };
        Debug.Log("Playing video from URL: " + url);
    }

    void StopVideo()
    {
        // Stop the video if the URL is null or invalid
        if (videoPlayer.isPlaying)
        {
            videoPlayer.Stop();
        }
        Debug.Log("Video stopped.");
    }
    private IEnumerator CheckConnectionCoroutine()
    {
        Debug.LogError("Checking");
        UnityWebRequest request = new UnityWebRequest("https://www.google.com");
        request.timeout = (int)5.0f;
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            UnityWebRequest request2 = UnityWebRequest.Get("https://metanoiavr.com/app/");
            request2.timeout = (int)5.0f;
            yield return request2.SendWebRequest();

            if (request2.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Website is working: " + request2.responseCode);
                
            }
            else
            {
                yield return new WaitForSeconds(5.0f);
                Debug.LogError("Website is not reachable: " + request2.error);
                errorMessage.text = "Dashboard is not reachable.";
            }
        }
        else
        {
            yield return new WaitForSeconds(5.0f);
            errorMessage.text = "Internet is Not Working.";
        }

    }
}

// Classes to match the JSON structure
[System.Serializable]
public class VideoData
{
    public string video_url;
}

[System.Serializable]
public class VideoResponse
{
    public VideoData data;
}
