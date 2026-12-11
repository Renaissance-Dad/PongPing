using UnityEngine;

public class LeftPaddleController : MonoBehaviour
{
    public Transform ball;         
    public float speed = 3f;       
    public float limitY = 4f;   // same as the right paddle

    void Start()
    {
        // start in the middle
        transform.position = new Vector3(transform.position.x, 0f, 0f);
    }

    void Update()
    {
        float targetY;

        if (ball.position.x < 0f)
        {
            // ball is on the AI's side → follow the ball
            targetY = ball.position.y;
        }
        else
        {
            // ball is on the player's side → go back to the middle
            targetY = 0f;
        }

        Vector3 pos = transform.position;

        // move towards targetY, but never more than speed * Time.deltaTime per frame
        pos.y = Mathf.MoveTowards(pos.y, targetY, speed * Time.deltaTime);
        pos.y = Mathf.Clamp(pos.y, -limitY, limitY);

        transform.position = pos;
    }
}
