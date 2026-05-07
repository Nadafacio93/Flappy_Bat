using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject obstaclePrefab; //Obstaculo que vai ser spawnado
    public float spawnInterval = 2f; //Intervalo entre cada spawn
    public Vector3 spawnPosition = new Vector3(14f, -2f, 0f); //Posição aonde ele vai spawnar
    private float timer; //Contador do intervalo

    //dificuldade do game
    public float MaximoY = 2.6f; //valor máximo do eixo Y do spawn
    public float MinimoY = -2.47f; //valor minimo do eixo Y do spawn
    private void Update()
    {
        if (PlayerController.Instance.gameStarted && !GameOver.Instance.IsGameOver)
        {
            timer -= Time.deltaTime; //Contador do intervalo
            if (timer <= 0f)
            {
                SpawnObstacle();
                timer = spawnInterval; //Reseta o contador
            }
        }
    }

    void SpawnObstacle()
    {
        spawnPosition.y = Random.Range(MinimoY, MaximoY); //Spawnando aleatório no Y
        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity); //Instancia o obstaculo
    }
}
