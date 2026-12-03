using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Música de antes de jugar: suena en bucle en el menú principal, baja un poco en la pantalla
/// "Cómo jugar" y se desvanece cuando empieza la partida. Se crea sola; no hace falta ponerla en la escena.
/// Para usar otra canción, reemplaza Assets/Resources/Audio/Musica/menu_sigilo.wav.
/// </summary>
public class MusicaMenu : MonoBehaviour
{
    private const string Pista = "Audio/Musica/menu_sigilo";
    private const float VolumenMenu = 0.55f, VolumenControles = 0.35f;
    private const float SegundosEntrada = 1.5f, SegundosSalida = 2f;

    private static MusicaMenu instancia;
    private AudioSource fuente;
    private bool enMenu;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Crear()
    {
        if (instancia != null) return;
        var go = new GameObject("MusicaMenu");
        DontDestroyOnLoad(go);
        instancia = go.AddComponent<MusicaMenu>();
    }

    private void Awake()
    {
        fuente = gameObject.AddComponent<AudioSource>();
        fuente.clip = Resources.Load<AudioClip>(Pista);
        fuente.loop = true; fuente.playOnAwake = false; fuente.spatialBlend = 0f; fuente.volume = 0f;
        fuente.ignoreListenerPause = true;
        if (fuente.clip == null) Debug.LogWarning($"[Música] No encontré Resources/{Pista}.");

        SceneManager.sceneLoaded += AlCargarEscena;
        enMenu = FindAnyObjectByType<MenuPrincipal>() != null;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
        if (instancia == this) instancia = null;
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo) => enMenu = FindAnyObjectByType<MenuPrincipal>() != null;

    private void Update()
    {
        if (fuente.clip == null) return;
        float objetivo = enMenu ? VolumenMenu : PantallaControles.Abierta ? VolumenControles : 0f;

        if (objetivo > 0f && !fuente.isPlaying) fuente.Play();
        float segundos = objetivo > fuente.volume ? SegundosEntrada : SegundosSalida;
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);   // que una carga larga no corte el desvanecido
        fuente.volume = Mathf.MoveTowards(fuente.volume, objetivo, VolumenMenu / segundos * dt);
        if (objetivo <= 0f && fuente.volume <= 0f && fuente.isPlaying) fuente.Stop();
    }
}
