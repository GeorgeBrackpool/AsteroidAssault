using UnityEngine;

public class MenuCursor : MonoBehaviour
{

    // This class is used to change the Menu Cursor to Visible when transitioning between Main scene to Menu scenes.

    private void Awake()
    {
        Cursor.visible = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
