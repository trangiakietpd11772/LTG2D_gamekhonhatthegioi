using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.BoolParameter;

public class TimeData : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public ScoreManager score;
    public TMP_Text timeText;
    public int totalTime;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

        if (!score.isFinish)
        {
            score.endTime = Mathf.FloorToInt(Time.time);
            totalTime = score.endTime - score.startTime;
            Debug.Log("Thời gian hiện tại: " + totalTime + " giây");
            timeText.text = "Time: " + totalTime.ToString() + " giây";
        }
        else
        {
            totalTime = score.endTime - score.startTime;
            timeText.text = "Time: " + totalTime.ToString() + " giây";
        }
    }
}
