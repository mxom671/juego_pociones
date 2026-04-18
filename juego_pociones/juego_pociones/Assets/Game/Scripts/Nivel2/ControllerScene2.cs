using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControllerScene2 : MonoBehaviour
{
    [Header("Referencias UI General")]
    public TextMeshProUGUI puntosMagicosText;
    public GameObject panelVictoria;

    [Header("Configuración de la Poción")]
    [SerializeField] private Image[] objetivoSprites = new Image[2];
    [SerializeField] private TextMeshProUGUI[] objetivoTextos = new TextMeshProUGUI[2];

    private MisionData misionActual;

    void Start()
    {
        // Asegúrate de que RecipeManager también use MisionData
        misionActual = RecipeManager.Instance.GetRecetaActual();
        InicializarUIObjetivos();
    }

    void Update()
    {
        ActualizarPuntajeUI();
        ActualizarProgresoReceta();
        VerificarSiPocionEstaLista();
    }

    void ActualizarPuntajeUI()
    {
        if (puntosMagicosText != null)
            puntosMagicosText.text = GameManager.Instance.PuntosMagicos.ToString();
    }

    public void VerificarSiPocionEstaLista()
    {
        if (RecipeManager.Instance.ValidarReceta())
        {
            SoundManager.PlaySound(SoundType.PocionLograda, 0.5f);
            if (panelVictoria != null) panelVictoria.SetActive(true);
            this.enabled = false;
        }
    }

    private void InicializarUIObjetivos()
    {
        if (misionActual == null || misionActual.objetivos == null) return;

        int limite = Mathf.Min(objetivoSprites.Length, misionActual.objetivos.Length);

        for (int i = 0; i < limite; i++)
        {
            // CAMBIO: Usamos .ingrediente en lugar de .itemName
            string nombreIngrediente = misionActual.objetivos[i].ingrediente;
            objetivoSprites[i].sprite = ObtenerSpriteDesdeResources(nombreIngrediente);
        }
    }

    private void ActualizarProgresoReceta()
    {
        // PROTECCIÓN: Si la misión no ha cargado, salimos sin dar error
        if (misionActual == null || misionActual.objetivos == null) return;

        int limite = Mathf.Min(objetivoTextos.Length, misionActual.objetivos.Length);

        for (int i = 0; i < limite; i++)
        {
            var obj = misionActual.objetivos[i];

            // PROTECCIÓN: Si el objetivo por alguna razón es nulo
            if (obj == null) continue;

            int cantidadTengo = GameManager.Instance.GetCantidadIngrediente(obj.ingrediente);

            if (objetivoTextos[i] != null)
            {
                objetivoTextos[i].text = $"{cantidadTengo}/{obj.cantidad}";
                objetivoTextos[i].color = (cantidadTengo >= obj.cantidad) ? Color.green : Color.white;
            }
        }
    }

    private Sprite ObtenerSpriteDesdeResources(string nombreIngrediente)
    {
        ColeccionableData data = GameDataLoader.Instance.ObtenerColeccionablePorNombre(nombreIngrediente);
        if (data == null) return null;

        // CAMBIO: Usamos "Potions/" que es donde están tus imágenes
        Sprite[] sprites = Resources.LoadAll<Sprite>("Potions/" + data.iconoId);
        return (sprites.Length > 0) ? sprites[0] : null;
    }

    public void ReiniciarNivel()
    {
        GameManager.Instance.Inventario.Clear();
        SceneController.Instance.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}