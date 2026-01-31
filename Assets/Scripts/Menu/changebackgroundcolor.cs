using UnityEngine;

public class ChangeBackgroundColor : MonoBehaviour
{
    public Color newColor = Color.black; 

    void Start()
    {
        // Try to get the Camera component attached to THIS GameObject
        Camera myCam = GetComponent<Camera>();

        // If it's not on this object, fall back to Camera.main
        if (myCam == null)
        {
            myCam = Camera.main;
        }

        // Check if we actually found a camera before using it
        if (myCam != null)
        {
            myCam.clearFlags = CameraClearFlags.SolidColor;
            myCam.backgroundColor = newColor;
        }
        else
        {
            Debug.LogError("ChangeBackgroundColor: No camera found in the scene or on this object!");
        }
    }
}