using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum PlacementCategory
{
    Buildings,
    Terrain,
    Vegetation,
    Items,
    Trees
}

[System.Serializable]
public class PlacedObject
{
    public PlacementCategory category;
    public Vector3 position;
    public float radius;

    public PlacedObject(PlacementCategory category, Vector3 position, float radius)
    {
        this.category = category;
        this.position = position;
        this.radius = radius;
    }
}

[System.Serializable]
public class PlacementCategoryConfig
{
    public PlacementCategory category;
    public GameObject[] prefabs;

    [Header("Physics")]
    public float drag = 8f;
    public float angularDrag = 8f;

    [Header("Placement")]
    public float radius = 1f;
}

[System.Serializable]
public class CategoryPrefabs
{
    public PlacementCategory category;
    public GameObject[] prefabs;
}

public class MapManager : MonoBehaviour
{
    [Header("Loading Screen")]
    public GameObject loadingScreen;

    [Range(0f, 1f)]
    public float generationProgress;

    public string generationStatus;

    [Header("Player Prefab")]
    public GameObject playerPrefab;

    [Header("Arena")]
    public float arenaRadius = 25f;
    public float spawnHeight = 20f;
    public Transform arenaCenter;

    [Header("Generation")]
    public int seed = 0;
    public bool randomSeedEachRun = true;
    private System.Random rng;

    [Header("Generation Timing")]
    public float objectSpawnDelay = 0.05f;
    public float categorySettleDelay = 2f;

    [Header("Parents")]
    public Transform arenaRoot;
    public Transform buildingParent;
    public Transform terrainParent;
    public Transform vegetationParent;
    public Transform itemsParent;
    public Transform treesParent;

    [Header("Category Counts")]
    public int buildingCount = 2;
    public int terrainCount = 12;
    public int vegetationCount = 100;
    public int itemsCount = 15;
    public int treesCount = 10;

    [Header("Category Configs")]
    public PlacementCategoryConfig[] categoryConfigs;

    public CategoryPrefabs[] categoryPrefabs;

    private List<PlacedObject> placedObjects = new List<PlacedObject>();
    private Coroutine generationRoutine;

    // ----------------------------------------------------

    public void GenerateArena()
    {
        if (generationRoutine != null)
            StopCoroutine(generationRoutine);

        generationRoutine = StartCoroutine(GenerateRoutine());
    }

    // ----------------------------------------------------

    private IEnumerator GenerateRoutine()
    {
        //ClearArena();

        generationProgress = 0f;
        generationStatus = "Generating arena...";

        yield return null;

        InitSeed();

        // BUILDING
        generationStatus = "Placing buildings...";
        yield return StartCoroutine(PlaceCategory(
            PlacementCategory.Buildings,
            buildingParent,
            count: buildingCount
            ));

        // TERRAIN
        generationStatus = "Placing terrain...";
        yield return StartCoroutine(PlaceCategory(
            PlacementCategory.Terrain,
            terrainParent,
            count: terrainCount
        ));
        generationProgress = 0.25f;
        yield return new WaitForSeconds(categorySettleDelay);

        // VEGETATION
        generationStatus = "Placing vegetation...";
        yield return StartCoroutine(PlaceCategory(
            PlacementCategory.Vegetation,
            vegetationParent,
            count: vegetationCount
        ));
        generationProgress = 0.5f;
        yield return new WaitForSeconds(categorySettleDelay);

        // ITEMS
        generationStatus = "Placing items...";
        yield return StartCoroutine(PlaceCategory(
            PlacementCategory.Items,
            itemsParent,
            count: itemsCount
        ));
        generationProgress = 0.75f;
        yield return new WaitForSeconds(categorySettleDelay);

        // TREES
        generationStatus = "Placing trees...";
        yield return StartCoroutine(PlaceCategory(
            PlacementCategory.Trees,
            treesParent,
            count: treesCount
        ));
        generationProgress = 1f;
        yield return new WaitForSeconds(categorySettleDelay);

        generationStatus = "Finalizing arena...";

        FinalizeArena();

        yield return null;
    }

    // ----------------------------------------------------

    private void InitSeed()
    {
        if (randomSeedEachRun)
            seed = Random.Range(int.MinValue, int.MaxValue);

        Random.InitState(seed);
        rng = new System.Random(seed);
        Debug.Log($"Arena seed: {seed}");
    }

    // ----------------------------------------------------

    private IEnumerator PlaceCategory(
        PlacementCategory category,
        Transform parent,
        int count
    )
    {
        int placed = 0;
        int attempts = 0;
        int maxAttempts = count * 15;

        while (placed < count && attempts < maxAttempts)
        {
            attempts++;

            Vector3 spawnPos = GetRandomPointAboveArena();
            GameObject obj = SpawnPrefabForCategory(category, spawnPos, parent);

            Rigidbody rb = obj.GetComponent<Rigidbody>();

            if (obj.GetComponent<NuggetManager>() != null) 
            {
                obj.GetComponent<NuggetManager>().enabled = false;
                obj.AddComponent<WakeNugget>();

            }



            yield return WaitForPhysicsSettle(rb);


            if (ValidatePlacement(obj, category))
            {
                AcceptPlacement(obj, category);
                placed++;
            }
            else
            {
                Destroy(obj);
            }

            if (objectSpawnDelay > 0f && category == PlacementCategory.Vegetation)
                yield return new WaitForSeconds(objectSpawnDelay);
        }
    }

    // ----------------------------------------------------

    private Vector3 GetRandomPointAboveArena()
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        float minRadius = 1f;
        float radius = Mathf.Sqrt(Random.Range(minRadius * minRadius, arenaRadius * arenaRadius));

        Vector3 offset = new Vector3(
            Mathf.Cos(angle) * radius,
            spawnHeight,
            Mathf.Sin(angle) * radius
        );

        return arenaCenter.position + offset;
    }

    // ----------------------------------------------------

    private IEnumerator WaitForPhysicsSettle(Rigidbody rb)
    {
        float timeout = 1.0f;
        float timer = 0f;

        while (
            (!IsGrounded(rb) || rb.velocity.magnitude > 0.05f)
            && timer < timeout
        )
        {
            timer += Time.deltaTime;
            yield return null;
        }
    }

    // ----------------------------------------------------

    private bool ValidatePlacement(GameObject obj, PlacementCategory category)
    {
        Vector3 pos = obj.transform.position;

        // Arena bounds (XZ)
        Vector2 flat = new Vector2(
            pos.x - arenaCenter.position.x,
            pos.z - arenaCenter.position.z
        );

        if (flat.magnitude > arenaRadius)
            return false;

        // Simple spacing rule
        float radius = GetObjectRadius(obj, category);

        if (category == PlacementCategory.Vegetation) return true;

        foreach (PlacedObject other in placedObjects)
        {
            float minDist = radius + other.radius;

            if (Vector3.Distance(pos, other.position) < minDist)
                return false;
        }

        return true;
    }

    // ----------------------------------------------------

    private void AcceptPlacement(GameObject obj, PlacementCategory category)
    {
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (obj.GetComponent<NuggetManager>() == null) 
        {
            rb.isKinematic = true;
        }

        float radius = GetObjectRadius(obj, category);

        placedObjects.Add(new PlacedObject(
            category,
            obj.transform.position,
            radius
        ));
    }
    // ----------------------------------------------------
    private bool IsGrounded(Rigidbody rb)
    {
        return Physics.Raycast(
            rb.position,
            Vector3.down,
            1.5f
        );
    }

    // ----------------------------------------------------

    private void FinalizeArena()
    {
        // World is now static
        Debug.Log("Arena generation complete");
        
    }

    // ----------------------------------------------------

    private void ClearArena()
    {
        if (arenaRoot != null)
            Destroy(arenaRoot.gameObject);

        placedObjects.Clear();
    }

    // ----------------------------------------------------
    // PLACEHOLDERS (you will fill these in)
    // ----------------------------------------------------

    private GameObject SpawnPrefabForCategory(
    PlacementCategory category,
    Vector3 position,
    Transform parent
)
    {
        GameObject prefab = GetRandomPrefab(category);
        if (prefab == null)
        {
            Debug.LogWarning($"No prefab for category {category}");
            return null;
        }

        GameObject obj = Instantiate(prefab, position, Quaternion.identity, parent);

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb == null) 
            rb = obj.AddComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = true;

        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        rb.drag = 0f;
        rb.angularDrag = 0.05f;
        obj.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        return obj;
    }

    private GameObject GetRandomPrefab(PlacementCategory category)
    {
        foreach (var entry in categoryPrefabs)
        {
            if (entry.category == category && entry.prefabs.Length > 0)
            {
                int index = rng.Next(entry.prefabs.Length);
                return entry.prefabs[index];
            }
        }
        return null;
    }

    private PlacementCategoryConfig GetConfig(PlacementCategory category)
    {
        foreach (var config in categoryConfigs)
        {
            if (config.category == category)
                return config;
        }
        return null;
    }


    private float GetObjectRadius(GameObject obj, PlacementCategory category)
    {
        PlacementCategoryConfig config = GetConfig(category);
        return config != null ? config.radius : 1f;
    }

    void Awake()
    {
        rng = new System.Random(seed);
    }

    IEnumerator Start()
    {
        if (loadingScreen != null)
            loadingScreen.SetActive(true);

        yield return StartCoroutine(GenerateRoutine());
        Instantiate(playerPrefab, arenaCenter.position + Vector3.up * 2f, Quaternion.identity);

        yield return null;

        if (loadingScreen != null)
            loadingScreen.SetActive(false);
    }


}
