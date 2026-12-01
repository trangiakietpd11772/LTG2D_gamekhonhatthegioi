using UnityEngine;

[CreateAssetMenu(fileName = "ScoreManager", menuName = "Scriptable Objects/ScoreManager")]
public class ScoreManager : ScriptableObject
{
    public string nextLevel;

    public bool isFinish;
    public int startTime;
    public int endTime;
    public int deaths;
}
