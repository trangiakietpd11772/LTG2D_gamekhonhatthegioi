using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NextLevel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created'
    public Button homebtn;
    public Button nextBtn;
    public ScoreManager score;
    void Start()
    {
        homebtn.onClick.AddListener(BackHome);
        nextBtn.onClick.AddListener(Next_Level);
    }

    // Update is called once per frame
    void Next_Level()
    {
        SceneManager.LoadScene(score.nextLevel);
        score.isFinish = false;
        score.startTime = Mathf.FloorToInt(Time.time);
    }
    void BackHome()
    {
        SceneManager.LoadScene("Intro");
    }
}
