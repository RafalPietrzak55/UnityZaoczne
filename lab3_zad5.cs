using System.Collections.Generic;
using UnityEngine;

public class Z5_UniqueCubeSpawner : MonoBehaviour
{
    public GameObject cubePrefab;
    public int count = 10;

    
    private readonly HashSet<Vector2Int> used = new HashSet<Vector2Int>();

    void Start()
    {
        if (cubePrefab == null)
        {
            Debug.LogError("Z5_UniqueCubeSpawner: przypnij cubePrefab w Inspectorze!");
            return;
        }

        int safety = 0;
        while (used.Count < count && safety < 5000)
        {
            safety++;

            int x = Random.Range(0, 10);
            int z = Random.Range(0, 10);

            var key = new Vector2Int(x, z);
            if (!used.Add(key)) continue;

           
            Vector3 pos = transform.position + new Vector3(x + 0.5f - 5f, 0.5f, z + 0.5f - 5f);
            Instantiate(cubePrefab, pos, Quaternion.identity);
        }
    }
}
