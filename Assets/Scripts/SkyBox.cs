using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkyBox : MonoBehaviour
{
    public float rotationAmount = 90.0f;

    private void Start()
    {
        RotateSkybox();
    }

    [ContextMenu("Rotate Skybox")]
    private void RotateSkybox()
    {
        
        RenderSettings.skybox.SetFloat("_Rotation",rotationAmount);
    }
}
