using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ControllerScene1 : MonoBehaviour
{
    [Header("Interfaz de Usuario")]
    public TextMeshProUGUI puntosText;
    public TextMeshProUGUI progresoText;

    [Header("Misión Aleatoria (Visual)")]
    [SerializeField] private Image[] objetivoSprites = new Image[2];
    [SerializeField] private TextMeshProUGUI[] objetivoTextos = new TextMeshProUGUI[2];

    [Header("Configuración de Escena")]
    public ItemSpawner itemSpawner;
    [SerializeField] private string nombreSiguienteEscena = "Nivel_2";

    private MisionData misionActual;
    private bool puedeSalir = false;

    void Start()
    {
        misionActual = RecipeManager.Instance.GetRecetaActual();
        InicializarUIObjetivos();
    }

    void Update()
    {
        ActualizarPuntajeUI();
        ActualizarBarraProgresoTotal();
        ActualizarProgresoMision();
        VerificarRequisitos();
    }

    void ActualizarPuntajeUI()
    {
        if (puntosText != null)
            puntosText.text = GameManager.Instance.PuntosMagicos.ToString();
    }

    void ActualizarBarraProgresoTotal()
    {
        if (progresoText != null && itemSpawner != null)
        {
            int recolectados = CalcularTotalRecolectados();
            int meta = itemSpawner.IngredientesTotales;
            progresoText.text = $"Total: {recolectados} / {meta}";
        }
    }

    private void ActualizarProgresoMision()
    {
        if (misionActual == null || misionActual.objetivos == null) return;
        int limite = Mathf.Min(objetivoTextos.Length, misionActual.objetivos.Length);
        for (int i = 0; i < limite; i++)
        {
            var obj = misionActual.objetivos[i];
            int cantidadTengo = GameManager.Instance.GetCantidadIngrediente(obj.ingrediente);
            if (objetivoTextos[i] != null)
            {
                objetivoTextos[i].text = $"{cantidadTengo}/{obj.cantidad}";
                objetivoTextos[i].color = (cantidadTengo >= obj.cantidad) ? Color.green : Color.white;
            }
        }
    }

    private void VerificarRequisitos()
    {
        if (RecipeManager.Instance.ValidarReceta())
        {
            if (!puedeSalir)
            {
                puedeSalir = true;
                Debug.Log("<color=cyan>¡Puerta habilitada!</color>");
            }
        }
    }

    public void AccionEntrarPortal()
    {
        if (puedeSalir)
        {
            SoundManager.PlaySound(SoundType.PocionLograda, 0.7f);
            SceneController.Instance.LoadScene(nombreSiguienteEscena);
        }
        else
        {
            Debug.Log("Aún te faltan ingredientes para completar la poción.");
        }
    }

    private void InicializarUIObjetivos()
    {
        if (misionActual == null || misionActual.objetivos == null) return;
        int limite = Mathf.Min(objetivoSprites.Length, misionActual.objetivos.Length);
        for (int i = 0; i < limite; i++)
        {
            string nombreIngrediente = misionActual.objetivos[i].ingrediente;
            ColeccionableData data = GameDataLoader.Instance.ObtenerColeccionablePorNombre(nombreIngrediente);
            if (data != null && objetivoSprites[i] != null)
            {
                Sprite[] sprites = Resources.LoadAll<Sprite>("Potions/" + data.iconoId);
                if (sprites.Length > 0) objetivoSprites[i].sprite = sprites[0];
            }
        }
    }

    private int CalcularTotalRecolectados()
    {
        int total = 0;
        foreach (var item in GameManager.Instance.GetInventarioCompleto())
        {
            total += item.Value;
        }
        return total;
    }
}