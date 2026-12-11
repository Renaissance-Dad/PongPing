using UnityEngine;
using UnityEngine.InputSystem;

public class RightPaddleController : MonoBehaviour
{
    // class variables
    public float speed = 8f;
    public float limitY = 4; // how far up/down the paddle can go


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // ESC clause when we launch in fullscreen
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            Application.Quit();

        // OTHER LOGIC
        float direction = 0f;

        if (Keyboard.current.upArrowKey.isPressed) direction = 1f;
        if (Keyboard.current.downArrowKey.isPressed) direction = -1f;

        Vector3 pos = transform.position;
        pos.y += direction * speed * Time.deltaTime;
        pos.y = Mathf.Clamp(pos.y, -limitY, limitY); // stops it going off screen
        transform.position = pos;
    }
}
