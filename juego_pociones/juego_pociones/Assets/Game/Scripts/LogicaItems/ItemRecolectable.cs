using UnityEngine;

public class ItemRecolectable : MonoBehaviour
{
    [Header("Datos del Ingrediente (JSON)")]
    [SerializeField] private string itemName;
    [SerializeField] private int itemValue;
    [SerializeField] private string iconoId;

    [Header("Referencias")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    // Se llama desde el ItemSpawner al crear el objeto
    public void Configurar(ColeccionableData data, Sprite sprite)
    {
        itemName = data.nombre;
        itemValue = data.valor;
        iconoId = data.iconoId;

        gameObject.name = "Ingrediente_" + data.nombre;

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null && sprite != null)
        {
            spriteRenderer.sprite = sprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Requisito 8: Uso de colisiones mediante OnTriggerEnter
        if (!other.CompareTag("Player")) return;

        Debug.Log($"Recolectado: {itemName} para la poción.");

        // CAMBIOS PARA EL TALLER:
        // 1. Usamos el nuevo método del GameManager (RecolectarIngrediente)
        GameManager.Instance.RecolectarIngrediente(itemName, itemValue);

        // 2. Usamos el nuevo nombre del sonido en el Enum
        SoundManager.PlaySound(SoundType.RecolectarIngrediente);

        // Destruimos el objeto para que no se recolecte dos veces
        Destroy(gameObject);
    }

    public string GetItemName() => itemName;
}