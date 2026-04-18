using UnityEngine;
using System.IO;

public class GameDataLoader : MonoBehaviour
{
    public static GameDataLoader Instance;

    [Header("Configuración de Archivo")]
    [SerializeField] private string fileName = "GameData.json";

    public GameData gameData;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadGameData();
    }

    private void LoadGameData()
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            gameData = JsonUtility.FromJson<GameData>(json);
            Debug.Log("<color=green>GameData Cargado.</color>");
        }
        else
        {
            Debug.LogError("ERROR: No se encontró el JSON en: " + path);
        }
    }

    public ColeccionableData ObtenerColeccionablePorNombre(string nombre)
    {
        if (gameData?.ingredientes == null) return null;
        foreach (var item in gameData.ingredientes)
        {
            if (item.nombre == nombre) return item;
        }
        return null;
    }

    public MisionData ObtenerMisionPorId(int id)
    {
        if (gameData?.recetas == null) return null;
        foreach (var m in gameData.recetas)
        {
            if (m.id == id) return m;
        }
        return null;
    }
}