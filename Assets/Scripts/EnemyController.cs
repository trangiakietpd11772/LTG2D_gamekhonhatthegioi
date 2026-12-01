using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class EnemyController : MonoBehaviour
{
    public GameObject enemy_1;
    public GameObject enemy_2;
    public GameObject enemy_3;
    public GameObject enemy_4;

    public float speed = 3f;
    public float distance = 13f;
    public float time;

    void Start()
    {
        enemy_1 = GameObject.FindWithTag("enemy_1");
        enemy_2 = GameObject.FindWithTag("enemy_2");
        enemy_3 = GameObject.FindWithTag("enemy_3");
        enemy_4 = GameObject.FindWithTag("enemy_4");

    }

    void Update()
    {
            time += Time.deltaTime * speed; // Nhân với speed để kiểm soát tốc độ
        float moveX = Mathf.Sin(time) * distance * Time.deltaTime; // Giảm bớt quãng đường

        enemy_1.transform.Translate(moveX, 0, 0);
        enemy_2.transform.Translate(-moveX, 0, 0);
        enemy_3.transform.Translate(moveX, 0, 0);
        enemy_4.transform.Translate(-moveX, 0, 0);
    }
}

