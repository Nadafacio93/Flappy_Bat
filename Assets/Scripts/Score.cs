using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    private float score = 0f;
    [SerializeField] private TextMeshProUGUI scoreText;

    //Aumentar a dificuladde
    private int level = 1;
    private float proximoLevel = 30f;

    public GameObject background;
    public Material[] backgroundMaterials;
    private int ultimoLevel = 1;
    void Update()
    {
        if (PlayerController.Instance.gameStarted && !GameOver.Instance.IsGameOver)
        {
            sistemaPontos();
            if (level > ultimoLevel)
            {
                TrocarBackground();
                ultimoLevel = level;
            }
        }
    }
    private void sistemaPontos()
    {
        score += Time.deltaTime;
        scoreText.text = "SCORE: " + Mathf.FloorToInt(score).ToString();
    }

    public int GanhaLevel()
    {
        if (score >= proximoLevel)
        {
            level++;
            proximoLevel += 30f;
        }
        return level;
    }

    private void TrocarBackground()
    {
        if (backgroundMaterials.Length > (level -1))
        {
            background.GetComponent<Renderer>().material = backgroundMaterials[level - 1];
        }
    }
}
