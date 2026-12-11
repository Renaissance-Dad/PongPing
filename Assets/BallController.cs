using UnityEngine;
using TMPro;

public class Ball : MonoBehaviour
{
    public float startSpeed = 3f;
    public float speedUp = 0.5f;

    public TMP_Text leftScoreText;    // connect with AiScore
    public TMP_Text rightScoreText;   // connect with PcScore

    public Collider2D paddle;         // connect with LeftPaddle 
    public Collider2D border;         // connect with TopBorder

    int leftScore = 0; 
    int rightScore = 0;

    float speed;
    float maxSpeed;

    public float maxBounceAngle = 60f;
    Vector2 direction;

    void Start()
    {
        // use true resolution to calc maxSpeed 
        Bounds ball = GetComponent<Collider2D>().bounds;
        float paddleZone = paddle.bounds.size.x + ball.size.x;
        float borderZone = border.bounds.size.y + ball.size.y;
        float zone = Mathf.Min(paddleZone, borderZone);
        maxSpeed = 0.9f * zone / Time.fixedDeltaTime;   // 10% margin

        ResetBall();
    }

    void FixedUpdate()
    {
        Vector2 velocity = direction * speed;
        // we use time.fixedDeltaTime
        transform.position += (Vector3)(velocity * Time.fixedDeltaTime);
    }

    void ResetBall()
    {
        transform.position = Vector3.zero;
        speed = startSpeed;

        float x = Random.value < 0.5f ? -1f : 1f;
        float y = Random.Range(-0.5f, 0.5f);
        direction = new Vector2(x, y).normalized;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Border"))
        {
            if (transform.position.y > other.transform.position.y)
                direction.y = Mathf.Abs(direction.y);
            else
                direction.y = -Mathf.Abs(direction.y);
        }

        if (other.CompareTag("Paddle"))
        {
            // left paddle always sends right, right paddle always sends left
            // we love ternary operators don't we ?
            float dirX = other.transform.position.x < 0f ? 1f : -1f;
            direction.x = dirX * Mathf.Abs(direction.x);

            // where did we hit? we clamp but -1 = bottom edge, 0 = centre, 1 = top edge
            float paddlehitzonegradient = (transform.position.y - other.bounds.center.y) / other.bounds.extents.y;
            paddlehitzonegradient = Mathf.Clamp(paddlehitzonegradient, -1f, 1f);

            // use paddlehitzonegradient to change the angle of the ball
            float angle = paddlehitzonegradient * maxBounceAngle * Mathf.Deg2Rad;
            direction = new Vector2(dirX * Mathf.Cos(angle), Mathf.Sin(angle));

            // here we basically take the maxSpeed or true value, whichever is lowest
            speed = Mathf.Min(speed + speedUp, maxSpeed);
           
        }

        if (other.CompareTag("LeftGoal"))
        {
            rightScore++;                              // ball got past the left paddle
            rightScoreText.text = rightScore.ToString();
            ResetBall();
        }

        if (other.CompareTag("RightGoal"))
        {
            leftScore++;                               // ball got past the right paddle
            leftScoreText.text = leftScore.ToString();
            ResetBall();
        }
    }
}
