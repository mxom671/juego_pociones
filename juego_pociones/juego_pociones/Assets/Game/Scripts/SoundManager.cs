using UnityEngine;
using System;

public enum SoundType
{
    RecolectarIngrediente, // Antes: Collect
    AmbienteBosque,        // Antes: Background
    PocionLograda,         // Antes: MissionComplete
    SaltoJugador           // Antes: jump
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private SoundList[] soundList;
    private static SoundManager instance;
    private AudioSource audioSource;

    private void Awake()
    {
        // Singleton y Persistencia (Punto 8 del PDF)
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(this);
        audioSource = GetComponent<AudioSource>();
    }

    public static void PlaySound(SoundType sound, float volume = 1f)
    {
        // Validación de seguridad para evitar errores de consola
        if (instance == null || instance.soundList.Length <= (int)sound) return;

        AudioClip[] clips = instance.soundList[(int)sound].Sounds;

        if (clips != null && clips.Length > 0)
        {
            AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];
            instance.audioSource.PlayOneShot(randomClip, volume);
        }
    }

#if UNITY_EDITOR
    private void OnEnable()
    {
        string[] names = Enum.GetNames(typeof(SoundType));
        Array.Resize(ref soundList, names.Length);
        for (int i = 0; i < soundList.Length; i++)
        {
            soundList[i].name = names[i];
        }
    }
#endif
}

[Serializable]
public struct SoundList
{
    public AudioClip[] Sounds { get => sounds; }
    [HideInInspector] public string name;
    [SerializeField] private AudioClip[] sounds;
}
