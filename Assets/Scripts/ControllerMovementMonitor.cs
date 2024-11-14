using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ControllerMovementMonitor : MonoBehaviour
{
    public UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInputInteractor xrControllerInteractor;
    public float movementThreshold = 0.01f;
    public float checkInterval = 0.1f;

    private Vector3 previousPosition;
    private bool isMoving;


    public GameObject menu;
    public GameObject visual;
    public GameObject poke;
    public GameObject far;


    void Start()
    {
        if (xrControllerInteractor == null)
        {
            xrControllerInteractor = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInputInteractor>();
        }
        previousPosition = transform.position;
        InvokeRepeating(nameof(CheckMovement), 0, checkInterval);
    }

    void CheckMovement()
    {
        Vector3 currentPosition = transform.position;
        float distance = Vector3.Distance(currentPosition, previousPosition);

        if (distance > movementThreshold)
        {
            if (!isMoving)
            {
                OnStartMoving();
            }
            isMoving = true;
        }
        else
        {
            if (isMoving)
            {
                OnStopMoving();
            }
            isMoving = false;
        }

        previousPosition = currentPosition;
    }

    void OnStartMoving()
    {
        if (menu)
        {
        menu.SetActive(true);
        }
        visual.SetActive(true);
        poke.SetActive(true);
        far.SetActive(true);
    }

    void OnStopMoving()
    {
        if (menu)
        {
        menu.SetActive(false);
        }
        visual.SetActive(false);
        poke.SetActive(false);
        far.SetActive(false);
    }
}