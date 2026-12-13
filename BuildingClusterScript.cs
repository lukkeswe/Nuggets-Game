using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingClusterScript : MonoBehaviour
{
    [Header("Building Cluster Settings")]
    public int numberOfBuildings = 6;
    public float buildingSpacing = 3f;
    public float streetWidth = 3f;

    [Header("Building Prefab")]
    public GameObject buildingPrefab;

    private void Start()
    {
        Generate();
    }

    public void Generate()
    {
        for (int  i = 0;  i < numberOfBuildings;  i++)
        {
            float x = (i - (numberOfBuildings - 1) / 2f) * buildingSpacing;

            SpawnBuilding(x, streetWidth / 2f, 0f);
            SpawnBuilding(x, -streetWidth / 2f, 180f);
        }
    }

    private void SpawnBuilding(float x, float z, float rot)
    {
        Vector3 position = transform.position + new Vector3(x, 0f, z);

        Quaternion buildingRotation = Quaternion.Euler(0f, rot, 0f);

        Instantiate(
            buildingPrefab,
            position,
            buildingRotation,
            transform
        );
    }
}
