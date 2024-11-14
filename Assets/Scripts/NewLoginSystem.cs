using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Net.Http;
using System.Threading.Tasks;
using System;
using UnityEngine.Networking;

public class NewLoginSystem : MonoBehaviour
{
    public TMP_InputField email;
    public TMP_InputField password;
    public TextMeshProUGUI errorMessage;
    public GameObject gamePanel;
    public GameObject loginPanel;
    private const string EmailKey = "user_email";
    private const string PasswordKey = "user_password";
    private bool isManualLogin = false;
    public static NewLoginSystem singleton;
    public bool isLoggedIn = false;
    private string testUrl = "https://www.google.com";  
    private float timeout = 5.0f;  


    private void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public IEnumerator Start()
    {
        StartCoroutine(LoginCoroutine("mincomedy123@gmail.com","123456789"));

        yield return new WaitForSeconds(1);
        if (isLoggedIn)
        {
            loginPanel.SetActive(false);
            gameObject.SetActive(true);
        }
        else
        {
            AutoLogin();
        }
        
    }

    public void OnLoginButtonClick()
    {
        string emailText = email.text;
        string passwordText = password.text;

        

        isManualLogin = true;
        TestFunAsync(emailText, passwordText, saveCredentials: true);
        StopCoroutine(CheckConnectionCoroutine());
        StartCoroutine(CheckConnectionCoroutine());
        StartCoroutine(Clearmessage());

    }

    private void AutoLogin()
    {
        if (PlayerPrefs.HasKey(EmailKey) && PlayerPrefs.HasKey(PasswordKey))
        {
            string savedEmail = PlayerPrefs.GetString(EmailKey);
            string savedPassword = PlayerPrefs.GetString(PasswordKey);
            isManualLogin = false;
            TestFunAsync(savedEmail, savedPassword, saveCredentials: false);
        }
        else
        {
            ShowLoginPanel();
        }
    }

    public async void TestFunAsync(string emailText, string passwordText, bool saveCredentials)
    {
        using (var client = new HttpClient())
        using (var request = new HttpRequestMessage(HttpMethod.Post, "https://metanoiavr.com/app/api/login"))
        {
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(emailText), "email");
            content.Add(new StringContent(passwordText), "password");
            request.Content = content;

            try
            {
                var response = await client.SendAsync(request);
                //Debug.LogError(response);
                //Debug.LogError(response.Content);
                //Debug.LogError(response.StatusCode);


                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Debug.Log("Login successful");
                    if (saveCredentials)
                    {
                        SaveCredentials(emailText, passwordText);
                    }
                    OnLoginSuccess(responseBody);  // Call the success handler
                    isLoggedIn = true;
                }
                else
                {
                    string errorResponse = await response.Content.ReadAsStringAsync();
                    Debug.LogError("Login failed");
                    OnLoginFailure(errorResponse);  // Call the failure handler
                }
            }
            catch (HttpRequestException e)
            {
                Debug.LogError($"Request error: {e.Message}");
                OnLoginFailure(e.Message);  // Call the failure handler
            }
            catch (TaskCanceledException e)
            {
                Debug.LogError($"Request canceled: {e.Message}");
                OnLoginFailure(e.Message);  // Call the failure handler
            }
            catch (Exception e)
            {
                Debug.LogError($"Unexpected error: {e.Message}");
                OnLoginFailure(e.Message);  // Call the failure handler
            }
        }
    }

    private void OnLoginSuccess(string response)
    {
        Debug.Log("Successfully logged in: " + response);
        //loginPanel.SetActive(false);

        // Parse the JSON response
        LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response);

        // Extract the token and save it in PlayerPrefs
        if (loginResponse != null && loginResponse.data != null)
        {
            string token = loginResponse.data.token;
            PlayerPrefs.SetString("token", token);
            PlayerPrefs.Save(); // Make sure to save the PlayerPrefs

            Debug.Log("Token saved: " + PlayerPrefs.GetString("token"));
        }
        else
        {
            Debug.LogError("Failed to parse the login response.");
        }

        // Call AfterLogin only if it's a manual login
        if (isManualLogin)
        {
            MenuManager.singleton.AfterLogin();
        }

    }

    private void OnLoginFailure(string error)
    {
        Debug.LogError("Failed to log in: " + error);
        ShowErrorMessage();
        //ClearCredentials();  // Clear saved credentials if login fails
        ShowLoginPanel();
    }

    private void ShowErrorMessage()
    {
       
        StopCoroutine(CheckConnectionCoroutine());
        StartCoroutine(CheckConnectionCoroutine());
        StartCoroutine(Clearmessage());
    }

    private void SaveCredentials(string email, string password)
    {
        PlayerPrefs.SetString(EmailKey, email);
        PlayerPrefs.Save();
        PlayerPrefs.SetString(PasswordKey, password);
        PlayerPrefs.Save();
    }

    private void ClearCredentials()
    {
        PlayerPrefs.DeleteKey(EmailKey);
        PlayerPrefs.DeleteKey(PasswordKey);
        PlayerPrefs.Save();
    }

    private void ShowLoginPanel()
    {
        loginPanel.SetActive(true);
        gamePanel.SetActive(false);
    }

    // Logout function
    public void Logout()
    {
        ClearCredentials();
        ShowLoginPanel();
    }

    [ContextMenu("inspector Login")]
    public void inpectorLogin()
    {
        string emailText = "user@g.com";
        string passwordText = "123456789";

        if (string.IsNullOrEmpty(emailText) || string.IsNullOrEmpty(passwordText))
        {
            //ShowErrorMessage("Email and password cannot be empty.");
            return;
        }

        isManualLogin = true;
        TestFunAsync(emailText, passwordText, saveCredentials: true);
    }
    public IEnumerator Clearmessage()
    {
        yield return new WaitForSeconds(2);
        errorMessage.text = "";
    }
    private IEnumerator CheckConnectionCoroutine()
    {
        Debug.LogError("Checking");
        UnityWebRequest request = new UnityWebRequest(testUrl);
        request.timeout = (int)timeout;
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            UnityWebRequest request2 = UnityWebRequest.Get("https://metanoiavr.com/app/");
            request2.timeout = (int)timeout;
            yield return request2.SendWebRequest();

            if (request2.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Website is working: " + request2.responseCode);
                errorMessage.text = "Login Failed, Check Credentials.";
            }
            else
            {
                Debug.LogError("Website is not reachable: " + request2.error);
                errorMessage.text = "Dashboard is not reachable.";
            }
        }
        else
        {
            errorMessage.text = "Internet is Not Working.";
        }

    }
    private IEnumerator LoginCoroutine(string email, string password)
    {
        // Create a form
        WWWForm form = new WWWForm();
        form.AddField("email", email);
        form.AddField("password", password);

        // Create a UnityWebRequest
        using (UnityWebRequest www = UnityWebRequest.Post("https://metanoiavr.com/app/api/login", form))
        {
            // Send the request and wait for a response
            yield return www.SendWebRequest();

            // Check for errors
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Login failed: " + www.error);
            }
            else
            {
                Debug.LogError("Login successful: " + www.downloadHandler.text);
                // Handle successful login (e.g., parse response)
            }
        }
    }

}
[System.Serializable]
public class LoginResponse
{
    public bool success;
    public string message;
    public Data data;
}

[System.Serializable]
public class Data
{
    public string token;
    public string profile;
}