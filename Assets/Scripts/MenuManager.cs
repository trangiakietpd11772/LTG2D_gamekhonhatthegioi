using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UIElements.Button;

public class MenuManager : MonoBehaviour
{
    public GameObject levelSelect_UI;
    public VisualElement root;
    public Button play_btn;
    public Button levelSelect_btn;
    public ScoreManager score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(true);
        levelSelect_UI.SetActive(false);


        root = GetComponent<UIDocument>().rootVisualElement;
        play_btn = root.Q<Button>("Play_btn");
        levelSelect_btn = root.Q<Button>("LevelSelect_btn");
        score.isFinish = true;
        levelSelect_UI.SetActive(false);

        play_btn.clicked += () =>
        {
            SceneManager.LoadScene("Level 1");
            score.isFinish = false;
            score.startTime = Mathf.FloorToInt(Time.time);
        };

        levelSelect_btn.clicked += () =>
        {
            gameObject.SetActive(false);
            levelSelect_UI.SetActive(true);
        };
    }
}
