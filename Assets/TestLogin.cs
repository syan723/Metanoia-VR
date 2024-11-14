using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class TestLogin : MonoBehaviour
{
    public TMP_InputField email;
    public TMP_InputField password;
   

    public void minCom122()
    {
          email.text = "mincomedy122@gmail.com";
          password.text = "123456789";
        NewLoginSystem.singleton.OnLoginButtonClick();
    }
    public void minCom123()
    {
        email.text = "mincomedy123@gmail.com";
        password.text = "123456789";
        NewLoginSystem.singleton.OnLoginButtonClick();
    }
}
