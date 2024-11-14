using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class VideoInfo
{
    public int id;
    public string title;
    public int category_id;
    public string video;
    public string image;
    public string type;
    public string created_at;
    public string updated_at;
    public CategoryInfo category;
}

[System.Serializable]
public class CategoryInfo
{
    public int id;
    public string name;
    public string image;
    public string created_at;
    public string updated_at;
}

[System.Serializable]
public class VideosResponse
{
    public bool success;
    public string message;
    public List<VideoInfo> data;
}

public class VideosManager : MonoBehaviour
{
    [Header("API Endpoint")]
    public string apiURL = "https://metanoiavr.com/app/api/videos";

    [Header("UI References")]
    [SerializeField]
    private Image[] category1Images;
    [SerializeField]
    private TMP_Text[] category1Texts;
    [SerializeField]
    private Image[] category2Images;
    [SerializeField]
    private TMP_Text[] category2Texts;
    [SerializeField]
    private Image[] category3Images;
    [SerializeField]
    private TMP_Text[] category3Texts;
    [SerializeField]
    private Image[] category4Images;
    [SerializeField]
    private TMP_Text[] category4Texts;
    [SerializeField]
    private Image[] category5Images;
    [SerializeField]
    private TMP_Text[] category5Texts;

    public string[] category1Links;
    public string[] category2Links;
    public string[] category3Links;
    public string[] category4Links;
    public string[] category5Links;

    public int[] category1Ids;
    public int[] category2Ids;
    public int[] category3Ids;
    public int[] category4Ids;
    public int[] category5Ids;

    private int themeIndex;
    private int sessionIndex;
    public string sessionLink;
    public static VideosManager singleton;

    private void Awake()
    {
        singleton = this;
    }

    void Start()
    {
        StartCoroutine(FetchVideos());
    }

    IEnumerator FetchVideos()
    {
        yield return new WaitForSeconds(2);
        // Retrieve token from PlayerPrefs
        string bearerToken = PlayerPrefs.GetString("token");

        // Create UnityWebRequest
        using (UnityWebRequest webRequest = UnityWebRequest.Get(apiURL))
        {
            // Set authorization header with bearer token
            webRequest.SetRequestHeader("Authorization", "Bearer " + bearerToken);

            // Send the request
            yield return webRequest.SendWebRequest();

            // Handle response
            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                // Parse JSON response
                VideosResponse videoResponse = JsonUtility.FromJson<VideosResponse>(webRequest.downloadHandler.text);

                // Filter videos by type "VR"
                videoResponse.data = videoResponse.data.FindAll(x => x.type == "VR");

                // Check if videos were fetched successfully
                if (videoResponse.success)
                {
                    // Loop through categories and update UI
                    for (int i = 0; i < MenuThemeManager.singleton.categories.Length; i++)
                    {
                        string category = MenuThemeManager.singleton.categories[i];
                        List<VideoInfo> matchedVideos = videoResponse.data.FindAll(x => x.category.name == category);

                        // Choose the appropriate arrays based on the category index
                        Image[] categoryImages = null;
                        TMP_Text[] categoryTexts = null;
                        string[] categoryLinks = null;
                        int[] categoryIds = null;

                        switch (i)
                        {
                            case 0:
                                categoryImages = category1Images;
                                categoryTexts = category1Texts;
                                categoryLinks = category1Links = new string[category1Images.Length];
                                categoryIds = category1Ids = new int[category1Images.Length];
                                break;
                            case 1:
                                categoryImages = category2Images;
                                categoryTexts = category2Texts;
                                categoryLinks = category2Links = new string[category2Images.Length];
                                categoryIds = category2Ids = new int[category2Images.Length];
                                break;
                            case 2:
                                categoryImages = category3Images;
                                categoryTexts = category3Texts;
                                categoryLinks = category3Links = new string[category3Images.Length];
                                categoryIds = category3Ids = new int[category3Images.Length];
                                break;
                            case 3:
                                categoryImages = category4Images;
                                categoryTexts = category4Texts;
                                categoryLinks = category4Links = new string[category4Images.Length];
                                categoryIds = category4Ids = new int[category4Images.Length];
                                break;
                            case 4:
                                categoryImages = category5Images;
                                categoryTexts = category5Texts;
                                categoryLinks = category5Links = new string[category5Images.Length];
                                categoryIds = category5Ids = new int[category5Images.Length];
                                break;
                            default:
                                Debug.LogError($"Category index {i} is out of range.");
                                break;
                        }

                        if (categoryImages != null && categoryTexts != null && categoryLinks != null && categoryIds != null)
                        {
                            // Update UI elements with matched video information
                            for (int j = 0; j < Mathf.Min(matchedVideos.Count, categoryImages.Length, categoryTexts.Length); j++)
                            {
                                categoryTexts[j].text = matchedVideos[j].title;
                                categoryLinks[j] = matchedVideos[j].video;
                                categoryIds[j] = matchedVideos[j].id;

                                // Download and assign image asynchronously
                                using (UnityWebRequest imageRequest = UnityWebRequestTexture.GetTexture(matchedVideos[j].image))
                                {
                                    yield return imageRequest.SendWebRequest();

                                    if (imageRequest.result == UnityWebRequest.Result.Success)
                                    {
                                        Texture2D texture = DownloadHandlerTexture.GetContent(imageRequest);
                                        categoryImages[j].sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
                                    }
                                    else
                                    {
                                        Debug.LogError($"Failed to download image: {imageRequest.error}");
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    Debug.LogError($"Failed to fetch videos: {videoResponse.message}");
                }
            }
            else
            {
                Debug.LogError($"Error fetching videos: {webRequest.error}");
            }
        }
    }

    public void SetThemeIndex(int index)
    {
        themeIndex = index;
    }

    public void setSessionIndex(int index)
    {
        sessionIndex = index;
        int videoId = -1;

        switch (themeIndex)
        {
            case 0:
                sessionLink = category1Links[sessionIndex];
                videoId = category1Ids[sessionIndex];
                break;
            case 1:
                sessionLink = category2Links[sessionIndex];
                videoId = category2Ids[sessionIndex];
                break;
            case 2:
                sessionLink = category3Links[sessionIndex];
                videoId = category3Ids[sessionIndex];
                break;
            case 3:
                sessionLink = category4Links[sessionIndex];
                videoId = category4Ids[sessionIndex];
                break;
            case 4:
                sessionLink = category5Links[sessionIndex];
                videoId = category5Ids[sessionIndex];
                break;
            default:
                Debug.LogError($"Theme index {themeIndex} is out of range.");
                break;
        }

        if (videoId != -1)
        {
            PlayerPrefs.SetInt("CurrentVideoId", videoId);
            PlayerPrefs.Save();
            StartCoroutine(SessionIncrement(PlayerPrefs.GetInt("CurrentVideoId"), PlayerPrefs.GetString("token")));
            Debug.Log("Current Video Id : " + PlayerPrefs.GetInt("CurrentVideoId"));
        }
    }

    private IEnumerator SessionIncrement(int id, string bearerToken)
    {
        string url = "https://vr.evolvsolution.com/app/api/video_play/" + id;
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            // Set the Authorization header with the Bearer token
            request.SetRequestHeader("Authorization", "Bearer " + bearerToken);

            // Send the request and wait for a response
            yield return request.SendWebRequest();

            // Check for errors
            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error fetching video data: " + request.error);
            }
            else
            {
                // Successfully received response
                string jsonResponse = request.downloadHandler.text;
                Debug.Log("Video data received: " + jsonResponse);

                // Process the JSON response here
                //ProcessVideoData(jsonResponse);
            }
        }
    }


}
