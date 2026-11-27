using UnityEngine;

public class BermudaMapGenerator : MonoBehaviour
{
    [Header("Configurações do Mapa Bermuda 2018")]
    public Vector3 mapSize = new Vector3(500, 0, 500);
    public int totalLootSpawns = 40;

    [Header("Prefabs de Loot")]
    public GameObject m4a1Prefab;
    public GameObject ak47Prefab;
    public GameObject medkitPrefab;

    void Start()
    {
        GenerateBermudaTerrain();
        SpawnLootItems();
    }

    void GenerateBermudaTerrain()
    {
        // Cria o terreno base verde clássico de 2018
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "BermudaGround";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(50, 1, 50); // Mapa de 500x500 metros
        
        Renderer renderer = ground.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = new Color(0.2f, 0.5f, 0.1f); // Verde relva 2018
        }
    }

    void SpawnLootItems()
    {
        // Espalha armas e itens aleatoriamente pelo mapa
        for (int i = 0; i < totalLootSpawns; i++)
        {
            float randomX = Random.Range(-200f, 200f);
            float randomZ = Random.Range(-200f, 200f);
            Vector3 spawnPos = new Vector3(randomX, 0.5f, randomZ);

            GameObject itemToSpawn = (i % 2 == 0) ? m4a1Prefab : ak47Prefab;
            if (itemToSpawn != null)
            {
                Instantiate(itemToSpawn, spawnPos, Quaternion.identity);
            }
        }
    }
}
