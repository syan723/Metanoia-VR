using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;

public class MenuThemeManager : MonoBehaviour
{
    public static MenuThemeManager singleton;
    public GameObject[] themeButtons;
    public TMP_Text[] buttonTexts;
    public string[] categories; 
    

    [System.Serializable]
    public class Video
    {
        public int id;
        public string title;
        public int category_id;
        public string video;
        public string image;
        public string type;
        public string created_at;
        public string updated_at;
    }

    [System.Serializable]
    public class Category
    {
        public int id;
        public string name;
        public string image;
        public string created_at;
        public string updated_at;
        public List<Video> video;
    }

    [System.Serializable]
    public class CategoryResponse
    {
        public bool success;
        public string message;
        public List<Category> data;
    }

    private void Awake()
    {
        singleton = this;
    }

    private void Start()
    {
        StartCoroutine(GetCategories(PlayerPrefs.GetString("token")));
    }

    IEnumerator GetCategories(string token)
    {
        using (UnityWebRequest request = UnityWebRequest.Get("https://vr.evolvsolution.com/api/category"))
        {
            // Set Bearer token header
            request.SetRequestHeader("Authorization", "Bearer " + token);

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                // Parse the response
                string json = request.downloadHandler.text;
                CategoryResponse response = JsonUtility.FromJson<CategoryResponse>(json);

                // Store category names in array
                categories = new string[response.data.Count];
                for (int i = 0; i < response.data.Count; i++)
                {
                    categories[i] = response.data[i].name;
                }

                // Use the categories
                ProcessCategories(response.data);
            }
        }
    }

    void ProcessCategories(List<Category> categories)
    {
        // Ensure buttonTexts and themeButtons arrays have matching lengths
        if (buttonTexts.Length != themeButtons.Length)
        {
            Debug.LogError("Mismatch: buttonTexts length does not match themeButtons length");
            return;
        }

        for (int i = 0; i < categories.Count; i++)
        {
            buttonTexts[i].text = categories[i].name;
            //Debug.Log("Category: " + categories[i].name);

            // Assuming themeButtons[i] has a child with an Image component
            Image imageComponent = themeButtons[i].GetComponent<Image>();
            if (imageComponent != null && !string.IsNullOrEmpty(categories[i].image))
            {
                StartCoroutine(LoadImage(categories[i].image, imageComponent));
            }
        }
    }

    IEnumerator LoadImage(string url, Image image)
    {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error downloading image: " + request.error);
            }
            else
            {
                Texture2D texture = DownloadHandlerTexture.GetContent(request);
                image.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f);
            }
        }
    }
}