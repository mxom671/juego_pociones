using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Inventario de Pociones")]

    private Dictionary<string, int> inventarioPociones = new();

    [SerializeField] private int puntosMagicos = 0;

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

    public void RecolectarIngrediente(string nombreIngrediente, int valor)
    {
        if (string.IsNullOrEmpty(nombreIngrediente)) return;


        string clave = nombreIngrediente.ToLower();

        if (!inventarioPociones.ContainsKey(clave))
            inventarioPociones[clave] = 0;

        inventarioPociones[clave] += 1;
        puntosMagicos += valor;

        Debug.Log($"<color=purple>Pociones:</color> Añadido {clave}. Tienes: {inventarioPociones[clave]}");
    }

    public int GetCantidadIngrediente(string nombre)
    {
        string clave = nombre.ToLower();
        return inventarioPociones.TryGetValue(clave, out int cantidad) ? cantidad : 0;
    }

    public void ResetearInventario()
    {
        inventarioPociones.Clear();
        puntosMagicos = 0;
    }

    public int PuntosMagicos { get => puntosMagicos; }
    public Dictionary<string, int> Inventario { get => inventarioPociones; }

    public Dictionary<string, int> GetInventarioCompleto()
    {
        return inventarioPociones;
    }
}