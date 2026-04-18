using UnityEngine;
using System.Collections.Generic;

public class ItemSpawner : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameDataLoader dataLoader;
    [SerializeField] private GameObject itemPrefab;

    [Header("Puntos de spawn")]
    [SerializeField] private Transform[] spawnPoints;

    public bool usarRecetaParaSpawn = true;
    [SerializeField] private List<SpawnItemConfig> itemsManuales;

    private int ingredientesTotalesSpawned = 0;

    // Propiedad que lee el ControllerScene1
    public int IngredientesTotales { get => ingredientesTotalesSpawned; }

    private void Start()
    {
        ingredientesTotalesSpawned = 0;
        if (usarRecetaParaSpawn) SpawnPorReceta();
        else SpawnManual();
    }

    void SpawnPorReceta()
    {
        MisionData recetaActiva = dataLoader.ObtenerMisionPorId(1);
        if (recetaActiva == null) return;

        int spawnIndex = 0;
        foreach (var objetivo in recetaActiva.objetivos)
        {
            ColeccionableData data = dataLoader.ObtenerColeccionablePorNombre(objetivo.ingrediente);
            if (data == null) continue;

            for (int i = 0; i < objetivo.cantidad; i++)
            {
                if (spawnIndex >= spawnPoints.Length) break;
                InstanciarIngrediente(data, spawnPoints[spawnIndex]);
                spawnIndex++;
            }
        }
    }

    void SpawnManual()
    {
        int spawnIndex = 0;
        foreach (var config in itemsManuales)
        {
            ColeccionableData data = dataLoader.ObtenerColeccionablePorNombre(config.ingrediente);
            if (data == null) continue;

            for (int i = 0; i < config.cantidad; i++)
            {
                if (spawnIndex >= spawnPoints.Length) break;
                InstanciarIngrediente(data, spawnPoints[spawnIndex]);
                spawnIndex++;
            }
        }
    }

    private void InstanciarIngrediente(ColeccionableData data, Transform punto)
    {
        GameObject obj = Instantiate(itemPrefab, punto.position, Quaternion.identity);
        ItemRecolectable scriptItem = obj.GetComponent<ItemRecolectable>();
        Sprite[] sprites = Resources.LoadAll<Sprite>("Potions/" + data.iconoId);
        Sprite s = (sprites.Length > 0) ? sprites[0] : null;
        scriptItem.Configurar(data, s);
        ingredientesTotalesSpawned++;
    }
}

[System.Serializable]
public class SpawnItemConfig
{
    public string ingrediente; 
    public int cantidad;
}
