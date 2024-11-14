using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class uiCotroller : MonoBehaviour
{
    public XRIDefaultInputActions action;
    public GameObject uiParent;
    public float minX = 3.172f;
    public float maxX = 1.172f;
    public float movementSpeed = 0.1f;
    private void Awake()
    {
   
        action = new();
        action.Enable();
        action.XRIRightHand.RAnalog1.performed += _ => Ranalog(_);

    }
    private void Ranalog(InputAction.CallbackContext context)
    {

        Vector2 inputVector = context.ReadValue<Vector2>();
        float xMovement = inputVector.y>0?1:-1;



    

        float newX =  (xMovement * movementSpeed*Time.deltaTime);
       

        newX =  Mathf.Clamp(uiParent.transform.position.x + newX, maxX, minX);
     


        uiParent.transform.position = new Vector3(newX, uiParent.transform.position.y, uiParent.transform.position.z);
    }
    
}
