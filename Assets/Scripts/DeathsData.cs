using TMPro;
using UnityEngine;

public class DeathsData : MonoBehaviour
{
    public ScoreManager score;
    public TMP_Text deathsText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        deathsText.text = "Deaths: " + score.deaths;
    }
}
