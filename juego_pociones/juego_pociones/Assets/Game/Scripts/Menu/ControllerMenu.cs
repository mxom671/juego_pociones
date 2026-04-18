using UnityEngine;

public class ControllerMenu : MonoBehaviour
{
    [Header("Paneles de Interfaz")]
    [SerializeField] private GameObject instruccionesPanel;

    private void Start()
    {
        // Nos aseguramos de que las instrucciones estén ocultas al empezar
        if (instruccionesPanel != null)
            instruccionesPanel.SetActive(false);
    }

    // --- MÉTODOS PARA LOS BOTONES ---

    /// <summary>
    /// Inicia la aventura de las pociones cargando la primera escena.
    /// </summary>
    public void Jugar()
    {
        // Usamos el nombre exacto de tu escena de recolección (ej: "EscenaBosque")
        SceneController.Instance.LoadScene("Nivel_1");
        SoundManager.PlaySound(SoundType.PocionLograda); // Un sonido de inicio
    }

    public void AbrirInstrucciones()
    {
        if (instruccionesPanel != null)
            instruccionesPanel.SetActive(true);
    }

    public void CerrarInstrucciones()
    {
        if (instruccionesPanel != null)
            instruccionesPanel.SetActive(false);
    }

    public void SalirDelJuego()
    {
        Debug.Log("Saliendo de la Forja de Pociones...");
        SceneController.Instance.QuitGame();
    }
}
