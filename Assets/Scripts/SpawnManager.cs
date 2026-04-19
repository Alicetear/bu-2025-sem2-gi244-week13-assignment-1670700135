using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;

    // 0 = Barrel, 1 = Barrier, 2 = StoneWall
    private const int ObstacleTypeCount = 3;

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 0, 2f);
    }

    void Spawn()
    {
        // 1.18 stop moving left when the game is over
        GameObject player = GameObject.Find("Player");
        bool isGameOver = player.GetComponent<PlayerController>().gameOver;
        if (isGameOver) 
        {
            return;
        }

        int obstacleType = Random.Range(0, ObstacleTypeCount);
        GameObject obstacle = ObstacleObjectPool.staticInstance.Acquire(obstacleType);
        if (obstacle == null)
        {
            return;
        }

        obstacle.transform.position = spawnPoint.position;
        obstacle.transform.rotation = Quaternion.identity;
        MoveLeft moveLeft = obstacle.GetComponent<MoveLeft>();
        if (moveLeft != null)
        {
            moveLeft.obstacleType = obstacleType;
        }
    }
}
