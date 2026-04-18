using System.Collections.Generic;
using UnityEngine;

public class RecipeManager : MonoBehaviour
{
    public static RecipeManager Instance;

    [Header("Referencias de Datos")]
    [SerializeField] private GameDataLoader dataLoader;

    private MisionData recetaActual;
    public int idRecetaActual = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Al empezar, elegimos una misión al azar
        CargarRecetaAleatoria();
    }

    public void CargarRecetaAleatoria()
    {
        if (dataLoader == null) dataLoader = GameDataLoader.Instance;

        // Validamos que existan recetas en el JSON
        if (dataLoader.gameData != null && dataLoader.gameData.recetas.Length > 0)
        {
            int indiceRandom = Random.Range(0, dataLoader.gameData.recetas.Length);
            recetaActual = dataLoader.gameData.recetas[indiceRandom];
            idRecetaActual = recetaActual.id;
            Debug.Log($"<color=orange>Misión Aleatoria:</color> {recetaActual.nombre}");
        }
    }

    public bool ValidarReceta()
    {
        if (recetaActual == null) return false;

        foreach (var objetivo in recetaActual.objetivos)
        {
            int cantidadTengo = GameManager.Instance.GetCantidadIngrediente(objetivo.ingrediente);
            if (cantidadTengo < objetivo.cantidad) return false;
        }
        return true;
    }

    public MisionData GetRecetaActual()
    {
        if (recetaActual == null) CargarRecetaAleatoria();
        return recetaActual;
    }
}