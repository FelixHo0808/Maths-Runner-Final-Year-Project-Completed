using System.Collections.Generic;
using UnityEngine;

public class MathsRunnerObstacleSpawner : MonoBehaviour
{
    [Header("Spawning")]
    public float spawnIntervalSeconds = 2f;
    public float spawnDistanceAhead = 25f;
    public float despawnDistanceBehind = 10f;

    [Header("Movement")]
    public float obstacleMoveSpeed = 10f;

    [Header("Obstacles")]
    public Vector3 obstacleScale = new Vector3(1f, 1f, 1f);
    public float obstacleY = 0.5f;
    public float spawnRadiusX = 4f;

    [Header("Optional Prefab")]
    public GameObject obstaclePrefab;

    private struct ActiveObstacle
    {
        public MathsRunnerObstacle obstacle;
        public Vector3 moveDir; // normalized direction toward the player at spawn-time
    }

    private readonly List<ActiveObstacle> activeObstacles = new List<ActiveObstacle>();
    private float timer;

    public void ResetRun()
    {
        timer = 0f;

        for (int i = 0; i < activeObstacles.Count; i++)
        {
            if (activeObstacles[i].obstacle != null)
                Destroy(activeObstacles[i].obstacle.gameObject);
        }

        activeObstacles.Clear();
    }

    private void Update()
    {
        var gm = MathsRunnerGameManager.Instance;
        if (gm == null) return;
        if (gm.IsGameOver) return;
        if (gm.IsQuestionActive) return;
        if (gm.player == null) return;

        timer += Time.deltaTime;
        while (timer >= spawnIntervalSeconds)
        {
            timer -= spawnIntervalSeconds;
            SpawnOne();
        }

        // Move obstacles along their spawn-time direction.
        float step = obstacleMoveSpeed * Time.deltaTime;
        for (int i = activeObstacles.Count - 1; i >= 0; i--)
        {
            var ao = activeObstacles[i];
            if (ao.obstacle == null)
            {
                activeObstacles.RemoveAt(i);
                continue;
            }

            ao.obstacle.transform.position += ao.moveDir * step;

            // Despawn once we've gone sufficiently "behind" the player along that movement direction.
            Vector3 toObstacle = ao.obstacle.transform.position - gm.player.transform.position;
            if (Vector3.Dot(toObstacle, ao.moveDir) < -despawnDistanceBehind)
            {
                Destroy(ao.obstacle.gameObject);
                activeObstacles.RemoveAt(i);
            }
            else
            {
                activeObstacles[i] = ao; // keep struct updated (moveDir is unchanged, but safe)
            }
        }
    }

    private void SpawnOne()
    {
        var gm = MathsRunnerGameManager.Instance;
        if (gm == null || gm.player == null) return;

        Vector3 forward = gm.player.transform.forward;
        if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward;
        forward.Normalize();

        Vector3 right = gm.player.transform.right;
        right.y = 0f;
        right.Normalize();

        float xOffset = Random.Range(-spawnRadiusX, spawnRadiusX);

        Vector3 pos = gm.player.transform.position
            + (forward * spawnDistanceAhead)
            + (right * xOffset);
        pos.y = obstacleY;

        GameObject go;
        if (obstaclePrefab != null)
        {
            go = Instantiate(obstaclePrefab, pos, Quaternion.identity);
        }
        else
        {
            go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.position = pos;
            go.name = "MathObstacle";
        }

        go.transform.localScale = obstacleScale;

        var obstacle = go.GetComponent<MathsRunnerObstacle>();
        if (obstacle == null)
            obstacle = go.AddComponent<MathsRunnerObstacle>();

        // Make sure the obstacle is a trigger so we can pause for the question.
        var col = go.GetComponent<Collider>();
        if (col != null) col.isTrigger = true;

        var q = MathsRunnerGameManager.GenerateQuestion(MathsRunnerGameManager.Instance.Score);
        obstacle.Setup(q.answer, q.questionText);

        activeObstacles.Add(new ActiveObstacle
        {
            obstacle = obstacle,
            moveDir = -forward
        });
    }
}

