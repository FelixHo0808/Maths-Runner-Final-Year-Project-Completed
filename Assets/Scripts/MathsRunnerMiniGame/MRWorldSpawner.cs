using System.Collections.Generic;
using UnityEngine;

public class MRWorldSpawner : MonoBehaviour
{
    public MRRunnerPlayer player;

    [Header("Ground")]
    public GameObject groundPrefab;
    public float groundLength = 30f;
    public int initialGroundCount = 6;
    public float groundY = 0f;

    [Header("Lane choice rows")]
    public float rowSpacing = 14f;
    public float rowTriggerCenterY = 0.15f;
    public float firstBatchAhead = 30f;

    [Header("Obstacles")]
    [Range(0f, 1f)]
    public float obstacleSpawnChance = 0.35f;
    public float obstacleHeight = 0.9f;
    public float obstacleZJitter = 4f;

    private readonly Queue<GameObject> grounds = new Queue<GameObject>();
    private readonly List<GameObject> dynamicObjects = new List<GameObject>();
    private float nextGroundZ;

    public void BuildInitialWorld()
    {
        ClearAll();

        nextGroundZ = 0f;
        for (int i = 0; i < initialGroundCount; i++) SpawnGround();

        if (player != null && MRMiniGameManager.Instance != null)
        {
            float z0 = player.transform.position.z + firstBatchAhead;
            SpawnWallBatch(z0);
        }
    }

    private void Update()
    {
        if (player == null) return;
        if (MRMiniGameManager.Instance != null && MRMiniGameManager.Instance.IsGameOver) return;

        float playerZ = player.transform.position.z;

        while (nextGroundZ < playerZ + (initialGroundCount - 1) * groundLength) SpawnGround();

        while (grounds.Count > 0)
        {
            var oldest = grounds.Peek();
            if (oldest == null)
            {
                grounds.Dequeue();
                continue;
            }

            if (oldest.transform.position.z + groundLength < playerZ - groundLength)
            {
                Destroy(oldest);
                grounds.Dequeue();
            }
            else break;
        }

        for (int i = dynamicObjects.Count - 1; i >= 0; i--)
        {
            if (dynamicObjects[i] == null)
            {
                dynamicObjects.RemoveAt(i);
                continue;
            }

            if (dynamicObjects[i].transform.position.z < playerZ - 24f)
            {
                Destroy(dynamicObjects[i]);
                dynamicObjects.RemoveAt(i);
            }
        }
    }

    public void SpawnWallBatch(float startZ)
    {
        if (player == null || MRMiniGameManager.Instance == null) return;
        int[] answers = MRMiniGameManager.Instance.GetCurrentAnswers();
        float z = startZ + rowSpacing;
        SpawnVerticalWall(z, answers);
    }

    private void SpawnVerticalWall(float z, int[] answers)
    {
        var root = new GameObject("MathWall");
        var wall = root.AddComponent<MRMathWall>();

        int correctIndex = MRMiniGameManager.Instance.correctZoneIndex;
        int correctValue = MRMiniGameManager.Instance.GetCurrentAnswers()[correctIndex];

        wall.BuildWall(player.laneWidth, player.laneCount, z, answers, correctValue);
        dynamicObjects.Add(root);
    }

    private void SpawnObstacleRow(float z)
    {
        int lane = Random.Range(0, player.laneCount);
        float x = player.LaneToX(lane);

        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "LaneObstacle";
        cube.transform.position = new Vector3(x, groundY + obstacleHeight * 0.5f, z);
        cube.transform.localScale = new Vector3(player.laneWidth * 0.55f, obstacleHeight, 1.2f);
        cube.AddComponent<MRObstacle>();

        var col = cube.GetComponent<Collider>();
        if (col != null) col.isTrigger = false;

        var r = cube.GetComponent<Renderer>();
        if (r != null) r.material.color = new Color(0.55f, 0.2f, 0.15f);

        dynamicObjects.Add(cube);
    }

    private void SpawnGround()
    {
        GameObject go;
        if (groundPrefab != null) go = Instantiate(groundPrefab);
        else
        {
            go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.localScale = new Vector3(12f, 1f, groundLength);
            go.name = "GroundTile";
        }
        go.transform.position = new Vector3(0f, groundY - 0.5f, nextGroundZ + groundLength * 1f);
        grounds.Enqueue(go);
        nextGroundZ += groundLength;
    }

    public void ClearLaneRowsAndObstacles()
    {
        for (int i = 0; i < dynamicObjects.Count; i++)
            if (dynamicObjects[i] != null) Destroy(dynamicObjects[i]);
        dynamicObjects.Clear();
    }

    public void ClearAll()
    {
        foreach (var g in grounds) if (g != null) Destroy(g);
        grounds.Clear();
        ClearLaneRowsAndObstacles();
    }
}