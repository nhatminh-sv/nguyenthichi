
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Obstacle Generation")]
    public int poolRowCount = 20;
    public float firstSpawnZ = 28f;
    public float minSpawnGap = 7f;
    public float maxSpawnGap = 10f;

    [Header("Lane Settings")]
    public float laneDistance = 2.5f;

    private class ObstacleRow
    {
        public GameObject root;
        public float z;
    }

    private readonly List<ObstacleRow> rows =
        new List<ObstacleRow>();

    private bool initialized;

    public void Initialize()
    {
        if (initialized) return;

        initialized = true;
        FindPlayer();
        ResetWorld();
    }

    private void FindPlayer()
    {
        if (player != null) return;

        PlayerController controller =
            FindFirstObjectByType<PlayerController>();

        if (controller != null)
            player = controller.transform;
    }

    public void ResetWorld()
    {
        foreach (ObstacleRow row in rows)
        {
            if (row.root != null)
                Destroy(row.root);
        }

        rows.Clear();

        float currentZ = firstSpawnZ;

        // Tạo sẵn tất cả hàng chướng ngại vật.
        for (int i = 0; i < poolRowCount; i++)
        {
            CreateRow(currentZ);

            currentZ += Random.Range(
                minSpawnGap,
                maxSpawnGap
            );
        }
    }

    public void Tick(float speed)
    {
        FindPlayer();

        if (player == null || rows.Count == 0)
            return;

        float furthestZ = GetFurthestZ();

        foreach (ObstacleRow row in rows)
        {
            if (row.root == null)
                continue;

            // Khi người chơi chạy qua hàng này,
            // chuyển hàng đó ra phía trước.
            if (row.z < player.position.z - 15f)
            {
                row.z = furthestZ + Random.Range(
                    minSpawnGap,
                    maxSpawnGap
                );

                furthestZ = row.z;

                row.root.transform.position =
                    new Vector3(0f, 0f, row.z);

                ClearRow(row.root);
                SpawnRowContents(row.root.transform);
            }
        }
    }

    private void CreateRow(float z)
    {
        GameObject root = new GameObject("ObstacleRow");

        root.transform.SetParent(transform);
        root.transform.position = new Vector3(0f, 0f, z);

        ObstacleRow row = new ObstacleRow
        {
            root = root,
            z = z
        };

        rows.Add(row);

        SpawnRowContents(root.transform);
    }

    private void SpawnRowContents(Transform parent)
    {
        // Chỉ chặn 1 hoặc 2 làn, luôn còn đường né.
        int blockedCount = Random.value < 0.65f ? 2 : 1;

        List<int> lanes = new List<int> { 0, 1, 2 };

        for (int i = 0; i < lanes.Count; i++)
        {
            int randomIndex = Random.Range(i, lanes.Count);

            int temp = lanes[i];
            lanes[i] = lanes[randomIndex];
            lanes[randomIndex] = temp;
        }

        for (int i = 0; i < blockedCount; i++)
        {
            CreateObstacle(lanes[i], parent);
        }
    }

    private void CreateObstacle(int lane, Transform parent)
    {
        float x = (lane - 1) * laneDistance;

        int type = Random.Range(0, 4);

        GameObject obstacle;

        switch (type)
        {
            case 0:
                obstacle = GameObject.CreatePrimitive(
                    PrimitiveType.Cube
                );
                obstacle.name = "Obstacle";
                obstacle.transform.localScale =
                    new Vector3(1.4f, 1.5f, 1.2f);
                break;

            case 1:
                obstacle = GameObject.CreatePrimitive(
                    PrimitiveType.Cube
                );
                obstacle.name = "LowObstacle";
                obstacle.transform.localScale =
                    new Vector3(1.5f, 0.8f, 1.2f);
                break;

            case 2:
                obstacle = GameObject.CreatePrimitive(
                    PrimitiveType.Cylinder
                );
                obstacle.name = "Barrel";
                obstacle.transform.localScale =
                    new Vector3(1.2f, 0.8f, 1.2f);
                break;

            default:
                obstacle = GameObject.CreatePrimitive(
                    PrimitiveType.Cube
                );
                obstacle.name = "TallObstacle";
                obstacle.transform.localScale =
                    new Vector3(1.6f, 2f, 0.8f);
                break;
        }

        obstacle.transform.SetParent(parent);

        obstacle.transform.localPosition = new Vector3(
            x,
            obstacle.transform.localScale.y / 2f,
            0f
        );

        obstacle.transform.localRotation = Quaternion.identity;

        Renderer renderer = obstacle.GetComponent<Renderer>();

        if (renderer != null)
        {
            Material material = new Material(
                Shader.Find("Universal Render Pipeline/Lit")
            );

            if (material.shader == null)
                material.shader = Shader.Find("Standard");

            material.color = new Color(
                Random.Range(0.7f, 1f),
                Random.Range(0.1f, 0.4f),
                Random.Range(0.1f, 0.3f)
            );

            renderer.material = material;
        }

        // Không sử dụng Tag Obstacle.
        // PlayerController nhận diện bằng tên vật thể.
    }

    private void ClearRow(GameObject root)
    {
        for (int i = root.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(root.transform.GetChild(i).gameObject);
        }
    }

    private float GetFurthestZ()
    {
        float furthest = float.MinValue;

        foreach (ObstacleRow row in rows)
        {
            if (row.z > furthest)
                furthest = row.z;
        }

        return furthest;
    }
}

