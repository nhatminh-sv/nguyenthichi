
using System.Collections.Generic;
using UnityEngine;

public class TrackGenerator : MonoBehaviour
{
    [Header("Track Settings")]
    public float segmentLength = 30f;
    public int segmentCount = 7;

    [Header("Road Settings")]
    public float roadWidth = 9.5f;
    public float roadHeight = 0.2f;
    public float laneDistance = 2.5f;

    [Header("Ground Settings")]
    public float groundWidth = 80f;

    [Header("Colors")]
    public Color roadColor = new Color(0.19f, 0.20f, 0.25f);
    public Color grassColor = new Color(0.20f, 0.58f, 0.34f);
    public Color lineColor = new Color(1f, 0.88f, 0.55f);

    private readonly List<GameObject> segments =
        new List<GameObject>();

    private Transform player;
    private bool initialized;

    public void Initialize()
    {
        if (initialized) return;

        initialized = true;

        PlayerController controller =
            FindFirstObjectByType<PlayerController>();

        if (controller != null)
            player = controller.transform;

        CreateTrack();
    }

    private void CreateTrack()
    {
        ClearTrack();

        for (int i = 0; i < segmentCount; i++)
        {
            CreateSegment(i * segmentLength);
        }
    }

    private void CreateSegment(float zPosition)
    {
        GameObject segment = new GameObject("TrackSegment");

        segment.transform.SetParent(transform);
        segment.transform.position =
            new Vector3(0f, 0f, zPosition);

        // Nền cỏ rộng, nối liền giữa các đoạn.
        CreateCube(
            segment.transform,
            "Grass",
            new Vector3(0f, -0.16f, segmentLength / 2f),
            new Vector3(groundWidth, 0.3f, segmentLength + 0.2f),
            grassColor
        );

        // Mặt đường chính.
        CreateCube(
            segment.transform,
            "Road",
            new Vector3(0f, -0.015f, segmentLength / 2f),
            new Vector3(roadWidth, roadHeight, segmentLength + 0.2f),
            roadColor
        );

        // Hai vạch phân làn.
        CreateCube(
            segment.transform,
            "LeftLaneLine",
            new Vector3(-laneDistance / 2f, 0.09f, segmentLength / 2f),
            new Vector3(0.07f, 0.025f, segmentLength),
            lineColor
        );

        CreateCube(
            segment.transform,
            "RightLaneLine",
            new Vector3(laneDistance / 2f, 0.09f, segmentLength / 2f),
            new Vector3(0.07f, 0.025f, segmentLength),
            lineColor
        );

        segments.Add(segment);
    }

    private void CreateCube(
        Transform parent,
        string objectName,
        Vector3 localPosition,
        Vector3 scale,
        Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        obj.name = objectName;
        obj.transform.SetParent(parent);

        obj.transform.localPosition = localPosition;
        obj.transform.localScale = scale;

        Renderer renderer = obj.GetComponent<Renderer>();

        if (renderer != null)
        {
            Material material = new Material(
                Shader.Find("Universal Render Pipeline/Lit")
            );

            if (material.shader == null)
                material.shader = Shader.Find("Standard");

            material.color = color;
            renderer.material = material;
        }
    }

    public void Tick(float speed)
    {
        if (player == null)
        {
            PlayerController controller =
                FindFirstObjectByType<PlayerController>();

            if (controller != null)
                player = controller.transform;
        }

        if (player == null || segments.Count == 0)
            return;

        // Đưa đoạn đường phía sau lên phía trước.
        for (int i = 0; i < segments.Count; i++)
        {
            GameObject segment = segments[i];

            if (segment == null)
                continue;

            float segmentEnd =
                segment.transform.position.z + segmentLength;

            if (segmentEnd < player.position.z - segmentLength)
            {
                float furthestZ = GetFurthestSegmentZ();

                segment.transform.position = new Vector3(
                    0f,
                    0f,
                    furthestZ + segmentLength
                );
            }
        }
    }

    private float GetFurthestSegmentZ()
    {
        float furthestZ = float.MinValue;

        foreach (GameObject segment in segments)
        {
            if (segment != null &&
                segment.transform.position.z > furthestZ)
            {
                furthestZ = segment.transform.position.z;
            }
        }

        return furthestZ;
    }

    public void ResetWorld()
    {
        if (!initialized)
        {
            Initialize();
            return;
        }

        if (player == null)
        {
            PlayerController controller =
                FindFirstObjectByType<PlayerController>();

            if (controller != null)
                player = controller.transform;
        }

        ClearTrack();
        CreateTrack();
    }

    private void ClearTrack()
    {
        foreach (GameObject segment in segments)
        {
            if (segment != null)
                Destroy(segment);
        }

        segments.Clear();
    }
}
