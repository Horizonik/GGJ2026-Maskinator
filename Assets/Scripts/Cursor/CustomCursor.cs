using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    [Header("Cursor Settings")]
    public Texture2D initialCursorTexture;
    public Texture2D secondaryCursorTexture;
    public Vector2 hotSpot = Vector2.zero; 

    public bool is_initial = true;

    void Start()
    {
        Cursor.SetCursor(initialCursorTexture, hotSpot, CursorMode.Auto);
    }

    public void ChangeCursor()  
    {
        if (is_initial) 
        {
            Cursor.SetCursor(secondaryCursorTexture, hotSpot, CursorMode.Auto);
        }
        else
        {
            Cursor.SetCursor(initialCursorTexture, hotSpot, CursorMode.Auto);
        }
        
        is_initial = !is_initial;
    }
}