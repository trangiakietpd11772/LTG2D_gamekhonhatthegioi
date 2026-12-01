using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;
using Input = UnityEngine.Input;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;
    public Vector3 startPoint;
    public AudioSource respawnSound;
    public string currentLevel;
    public int currentLevel_num;
    public int nextLevel_num;
    public string nextLevel;
    public ScoreManager score;
    public Vector2 moveDirection;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        score.isFinish = false;
        score.deaths = 0;
        score.startTime = Mathf.FloorToInt(Time.time);

        currentLevel = SceneManager.GetActiveScene().name;
        Match level_num = Regex.Match(currentLevel, @"\d+");
        currentLevel_num = int.Parse(level_num.Value);
        nextLevel_num = currentLevel_num + 1;
        nextLevel = "Level " + nextLevel_num.ToString();
        score.nextLevel = nextLevel;
    }
    void Update()
    {
        float moveX = 0f;
        float moveY = 0f;

        if (Input.GetKey(KeyCode.UpArrow))
        {
            moveY = 1f;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            moveY = -1f;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            moveX = -1f;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            moveX = 1f;
        }

        moveDirection = new Vector2(moveX, moveY).normalized;

    }
    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + (speed * Time.fixedDeltaTime * moveDirection));
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("enemy_1") || collision.gameObject.CompareTag("enemy_2") 
            || collision.gameObject.CompareTag("enemy_3") || collision.gameObject.CompareTag("enemy_4")
            || collision.gameObject.CompareTag("Enemy"))
        {
            respawnSound.Play();
            score.deaths++;
            transform.position = startPoint;
        }
        if (collision.gameObject.CompareTag("Finish"))
        {
            score.isFinish = true;
            SceneManager.LoadScene("Complete");
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("MidLand"))
        {
            startPoint = transform.position;
        }
    }
}
