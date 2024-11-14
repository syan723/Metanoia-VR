using UnityEngine;

public class PlayerBoundary : MonoBehaviour
{
    public BoxCollider boundaryCollider;

    private void Start()
    {
        if (boundaryCollider == null)
        {
            Debug.LogError("Boundary Collider not found on object " + gameObject.name);
        }
    }

    private void LateUpdate()
    {
        Vector3 clampedPosition = transform.position;

    
        Bounds bounds = boundaryCollider.bounds;

     
        clampedPosition.x = Mathf.Clamp(transform.position.x, bounds.min.x, bounds.max.x);
        //clampedPosition.y = Mathf.Clamp(transform.position.y, bounds.min.y, bounds.max.y);
        clampedPosition.z = Mathf.Clamp(transform.position.z, bounds.min.z, bounds.max.z);

        transform.position = clampedPosition;
    }

    private void OnDrawGizmos()
    {
        if (boundaryCollider != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(boundaryCollider.bounds.center, boundaryCollider.bounds.size);
        }
    }
}