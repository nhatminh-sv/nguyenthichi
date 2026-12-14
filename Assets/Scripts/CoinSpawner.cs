
using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Coin Generation")]
    public int poolRowCount = 30;
    public float firstSpawnZ = 20f;
    public float minSpawnGap = 8f;
    public float maxSpawnGap = 12f;

    [Header("Coin Settings")]
    public float laneDistance = 2.5f;
    public float coinHeight = 1.2f;
    public float coinSpacing = 1.5f;
    public int coinsPerRow = 5;

    private class CoinRow
    {
        public GameObject root;
        public float z;
    }

    private readonly List<CoinRow> rows =
        new List<CoinRow>();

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
        foreach (CoinRow row in rows)
        {
            if (row.root != null)
                Destroy(row.root);
        }

        rows.Clear();

        float currentZ = firstSpawnZ;

        // Tạo sẵn toàn bộ cụm xu trước khi bắt đầu chạy.
        for (int i = 0; i < poolRowCount; i++)
        {
            CreateCoinRow(currentZ);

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

        foreach (CoinRow row in rows)
        {
            if (row.root == null)
                continue;

            // Chỉ chuyển cụm xu sau khi người chơi đã chạy qua.
            if (row.z < player.position.z - 15f)
            {
                row.z = furthestZ + Random.Range(
                    minSpawnGap,
                    maxSpawnGap
                );

                furthestZ = row.z;

                row.root.transform.position =
                    new Vector3(0f, 0f, row.z);

                ClearCoins(row.root);

                SpawnCoins(row.root.transform);
            }
        }
    }

    private void CreateCoinRow(float z)
    {
        GameObject root = new GameObject("CoinRow");

        root.transform.SetParent(transform);
        root.transform.position =
            new Vector3(0f, 0f, z);

        CoinRow row = new CoinRow
        {
            root = root,
            z = z
        };

        rows.Add(row);

        SpawnCoins(root.transform);
    }

    private void SpawnCoins(Transform parent)
    {
        // Chọn một làn để xếp thành hàng xu.
        int lane = Random.Range(0, 3);

        float x = (lane - 1) * laneDistance;

        for (int i = 0; i < coinsPerRow; i++)
        {
            float zOffset =
                i * coinSpacing;

            CreateCoin(
                parent,
                x,
                coinHeight,
                zOffset
            );
        }
    }

    private void CreateCoin(
        Transform parent,
        float x,
        float y,
        float z)
    {
        GameObject coin = GameObject.CreatePrimitive(
            PrimitiveType.Cylinder
        );

        coin.name = "Coin";

        coin.transform.SetParent(parent);

        coin.transform.localPosition =
            new Vector3(x, y, z);

        coin.transform.localRotation =
            Quaternion.Euler(90f, 0f, 0f);

        coin.transform.localScale =
            new Vector3(0.65f, 0.12f, 0.65f);

        Collider coinCollider =
            coin.GetComponent<Collider>();

        coinCollider.isTrigger = true;

        Rigidbody rb = coin.AddComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;

        Renderer renderer = coin.GetComponent<Renderer>();

        if (renderer != null)
        {
            Material material = new Material(
                Shader.Find("Universal Render Pipeline/Lit")
            );

            if (material.shader == null)
                material.shader = Shader.Find("Standard");

            material.color =
                new Color(1f, 0.75f, 0.05f);

            renderer.material = material;
        }

        // Sử dụng script thu thập xu đã có trong project.
        coin.AddComponent<CoinCollectible>();
    }

    private void ClearCoins(GameObject root)
    {
        for (int i = root.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(root.transform.GetChild(i).gameObject);
        }
    }

    private float GetFurthestZ()
    {
        float furthest = float.MinValue;

        foreach (CoinRow row in rows)
        {
            if (row.z > furthest)
                furthest = row.z;
        }

        return furthest;
    }
}
