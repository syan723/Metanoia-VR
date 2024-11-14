using System.Net;
using System.Net.Sockets;
using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using TMPro;

public class DeviceInfo : MonoBehaviour
{
    [System.Serializable]
    public class DeviceData
    {
        public string title;
        public string ip_address;
        public string mac_address;
    }

    [System.Serializable]
    public class DeviceDisconnectData
    {
        public string mac_address;
    }

    private bool isQuitting = false;

    string deviceModel = SystemInfo.deviceModel;
    string deviceManufacturer;
    string androidVersion;
    int sdkVersion;
    float batteryLevel;
    string deviceLanguage;
    string ipAddress;
    string macAddress;

    void Start()
    {
        deviceModel = SystemInfo.deviceModel;
        deviceManufacturer = GetManufacturer();
        androidVersion = GetAndroidVersion();
        sdkVersion = GetSDKVersion();
        batteryLevel = GetBatteryLevel();
        deviceLanguage = GetDeviceLanguage();
        ipAddress = GetLocalIPAddress();
        macAddress = GetMacAddress();

        string deviceInfo = $"Device Model: {deviceModel}\n" +
                            $"Device Manufacturer: {deviceManufacturer}\n" +
                            $"Android Version: {androidVersion}\n" +
                            $"SDK Version: {sdkVersion}\n" +
                            $"Battery Level: {batteryLevel}%\n" +
                            $"Device Language: {deviceLanguage}\n" +
                            $"IP Address: {ipAddress}\n" +
                            $"MAC Address: {macAddress}";

        DeviceData deviceData = new DeviceData
        {
            title = deviceModel,
            ip_address = ipAddress,
            mac_address = macAddress
        };

        StartCoroutine(PostDeviceData("https://metanoiavr.com/app/api/deivce_connected", deviceData));

       

        Debug.Log(deviceInfo);
    }
    public void Quit()
    {
        if (!isQuitting)
        {
            isQuitting = true;
            DeviceDisconnectData disconnectData = new DeviceDisconnectData
            {
                mac_address = macAddress
            };

            StartCoroutine(PostDeviceDisconnectData("https://metanoiavr.com/app/api/device_disconnected", disconnectData));
        }
    }

    private void OnApplicationQuit()
    {
        isQuitting = true;
        DeviceDisconnectData disconnectData = new DeviceDisconnectData
        {
            mac_address = macAddress
        };

        StartCoroutine(PostDeviceDisconnectData("https://vr.evolvsolution.com/app/api/device_disconnected", disconnectData));
    }

    private string GetManufacturer()
    {
        try
        {
            using (var buildClass = new AndroidJavaClass("android.os.Build"))
            {
                return buildClass.GetStatic<string>("MANUFACTURER");
            }
        }
        catch (System.Exception ex)
        {
            // Debug.LogError("Error getting manufacturer: " + ex.Message);
            return "Unknown";
        }
    }

    private string GetAndroidVersion()
    {
        try
        {
            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                return version.GetStatic<string>("RELEASE");
            }
        }
        catch (System.Exception ex)
        {
            // Debug.LogError("Error getting Android version: " + ex.Message);
            return "Unknown";
        }
    }

    private int GetSDKVersion()
    {
        try
        {
            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                return version.GetStatic<int>("SDK_INT");
            }
        }
        catch (System.Exception ex)
        {
            // Debug.LogError("Error getting SDK version: " + ex.Message);
            return -1;
        }
    }

    private float GetBatteryLevel()
    {
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var intentFilter = new AndroidJavaObject("android.content.IntentFilter", "android.intent.action.BATTERY_CHANGED"))
            using (var batteryIntent = currentActivity.Call<AndroidJavaObject>("registerReceiver", null, intentFilter))
            {
                int level = batteryIntent.Call<int>("getIntExtra", "level", -1);
                int scale = batteryIntent.Call<int>("getIntExtra", "scale", -1);
                return level / (float)scale * 100.0f;
            }
        }
        catch (System.Exception ex)
        {
            // Debug.LogError("Error getting battery level: " + ex.Message);
            return -1;
        }
    }

    private string GetDeviceLanguage()
    {
        try
        {
            using (var locale = new AndroidJavaClass("java.util.Locale"))
            using (var defaultLocale = locale.CallStatic<AndroidJavaObject>("getDefault"))
            {
                return defaultLocale.Call<string>("getLanguage");
            }
        }
        catch (System.Exception ex)
        {
            // Debug.LogError("Error getting device language: " + ex.Message);
            return "Unknown";
        }
    }

    private string GetLocalIPAddress()
    {
        try
        {
            foreach (var ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new System.Exception("No network adapters with an IPv4 address in the system!");
        }
        catch (System.Exception ex)
        {
            // Debug.LogError("Error getting local IP address: " + ex.Message);
            return "Unknown";
        }
    }

    private string GetMacAddress()
    {
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var wifiManager = currentActivity.Call<AndroidJavaObject>("getSystemService", "wifi"))
            using (var wifiInfo = wifiManager.Call<AndroidJavaObject>("getConnectionInfo"))
            {
                return wifiInfo.Call<string>("getMacAddress");
            }
        }
        catch (System.Exception ex)
        {
            // Debug.LogError("Error getting MAC address: " + ex.Message);
            return "Unknown";
        }
    }

    IEnumerator PostDeviceData(string url, DeviceData deviceData)
    {
        // Convert the DeviceData object to JSON
        string jsonData = JsonUtility.ToJson(deviceData);

        // Log the JSON data to be sent
        Debug.Log("Sending JSON data: " + jsonData);

        // Create a UnityWebRequest with the specified URL and method
        UnityWebRequest request = new UnityWebRequest(url, "POST");

        // Convert the JSON string to a byte array and attach it to the request body
        byte[] bodyRaw = new System.Text.UTF8Encoding().GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);

        // Set the content type header to application/json
        request.SetRequestHeader("Content-Type", "application/json");

        // Initialize a DownloadHandler to handle the response
        request.downloadHandler = new DownloadHandlerBuffer();

        // Send the request and wait for a response
        yield return request.SendWebRequest();

        // Handle the response
        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Request successful");
            Debug.Log("Response: " + request.downloadHandler.text);
        }
        else
        {
            Debug.LogError("Request failed: " + request.error);
            Debug.LogError("Response: " + request.downloadHandler.text);
        }
    }

    IEnumerator PostDeviceDisconnectData(string url, DeviceDisconnectData disconnectData)
    {
        // Convert the DeviceDisconnectData object to JSON
        string jsonData = JsonUtility.ToJson(disconnectData);

        // Log the JSON data to be sent
        Debug.Log("Sending JSON data: " + jsonData);

        // Create a UnityWebRequest with the specified URL and method
        UnityWebRequest request = new UnityWebRequest(url, "POST");

        // Convert the JSON string to a byte array and attach it to the request body
        byte[] bodyRaw = new System.Text.UTF8Encoding().GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);

        // Set the content type header to application/json
        request.SetRequestHeader("Content-Type", "application/json");

        // Initialize a DownloadHandler to handle the response
        request.downloadHandler = new DownloadHandlerBuffer();

        // Send the request and wait for a response
        yield return request.SendWebRequest();

        // Handle the response
        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Request successful");
            Debug.Log("Response: " + request.downloadHandler.text);
        }
        else
        {
            Debug.LogError("Request failed: " + request.error);
            Debug.LogError("Response: " + request.downloadHandler.text);
        }

        // After the request completes, allow the application to quit
        Application.Quit();
    }
}
