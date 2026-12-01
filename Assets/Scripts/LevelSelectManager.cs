using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class LevelSelectManager : MonoBehaviour
{
    public VisualElement root;
    public Button level1_btn;
    public Button level2_btn;
    public Button level3_btn;
    public Button level4_btn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        level1_btn = root.Q<Button>("Level1_btn");
        level2_btn = root.Q<Button>("Level2_btn");
        level3_btn = root.Q<Button>("Level3_btn");
        level4_btn = root.Q<Button>("Level4_btn");

        level1_btn.clicked += () =>
        {
            SceneManager.LoadScene("Level 1");
        };
        level2_btn.clicked += () =>
        {
            SceneManager.LoadScene("Level 2");
        };
        level3_btn.clicked += () =>
        {
            SceneManager.LoadScene("Level 3");
        };
        level4_btn.clicked += () =>
        {
            SceneManager.LoadScene("Level 4");
        };
    }
}
