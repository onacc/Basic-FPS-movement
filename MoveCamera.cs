using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    public Transform cameraPosition;

    void LateUpdate()
    {
        if (cameraPosition != null)
            transform.position = cameraPosition.position;
    }
}


