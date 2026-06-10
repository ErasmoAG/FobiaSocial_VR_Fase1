using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.Animations.Rigging;

public class ControladorExposicion : MonoBehaviour
{
    [Header("UI y Audio")]
    public TMP_Text textoReloj;
    public AudioSource audioAplausos;
    public float tiempoTotal = 600f; // 10 minutos en segundos

    [Header("Personajes y Miradas")]
    public Animator[] animadoresClase; // Pon 14 aquí y arrastra a todos
    public Rig[] rigsMiradas; // Pon 3 o 4 aquí y arrastra los "Rig 1" de enfrente

    private bool enCurso = false;
    private bool terminado = false;
    private bool bloqueado = false; // El candado maestro anti-spam
    private float tiempoRestante;

    void Start()
    {
        tiempoRestante = tiempoTotal;
        ActualizarTexto();
        SetMiradasWeight(0f); // Al iniciar, nadie te voltea a ver
    }

    void Update()
    {
        // CONTROL PARA PROBAR EN PC (Teclas 1 y 2)
        if (Input.GetKeyDown(KeyCode.Alpha1)) IniciarExposicion();
        if (Input.GetKeyDown(KeyCode.Alpha2)) FinalizarExposicion();

        if (enCurso && !terminado && !bloqueado)
        {
            tiempoRestante -= Time.deltaTime;
            if (tiempoRestante <= 0)
            {
                tiempoRestante = 0;
                FinalizarExposicion(); // Se auto-termina si llega a cero
            }
            ActualizarTexto();
        }
    }

    void ActualizarTexto()
    {
        int min = Mathf.FloorToInt(tiempoRestante / 60);
        int seg = Mathf.FloorToInt(tiempoRestante % 60);
        textoReloj.text = string.Format("{0:00}:{1:00}", min, seg);
    }

    // FUNCIÓN PARA EL BOTÓN VERDE
    public void IniciarExposicion()
    {
        // Solo inicia si NO está corriendo y NO está bloqueado por los aplausos
        if (!enCurso && !bloqueado)
        {
            enCurso = true;
            terminado = false; // Resetea el estado final por si quieres reiniciar
            tiempoRestante = tiempoTotal; // El reloj vuelve a 10:00
            ActualizarTexto();

            StopAllCoroutines();
            StartCoroutine(TransicionMiradas(1f)); // PUM: Te clavan la mirada suavemente
        }
    }

    // FUNCIÓN PARA EL BOTÓN ROJO
    public void FinalizarExposicion()
    {
        // Solo termina si ESTÁ corriendo, NO ha terminado antes y NO está bloqueado
        if (enCurso && !terminado && !bloqueado)
        {
            enCurso = false;
            terminado = true;
            bloqueado = true; // Ponemos el candado: nadie toca botones ahora

            StartCoroutine(TransicionMiradas(0f)); // Dejan de verte

            if (audioAplausos != null) audioAplausos.Play();

            // Todos aplauden de golpe
            foreach (Animator anim in animadoresClase)
            {
                if (anim != null) anim.SetTrigger("Aplaudir");
            }

            StartCoroutine(RutinaFinAplausos());
        }
    }

    IEnumerator TransicionMiradas(float pesoObjetivo)
    {
        float t = 0;
        float[] pesosIniciales = new float[rigsMiradas.Length];
        for (int i = 0; i < rigsMiradas.Length; i++) pesosIniciales[i] = rigsMiradas[i] != null ? rigsMiradas[i].weight : 0;

        while (t < 1f)
        {
            t += Time.deltaTime; // Velocidad de giro
            for (int i = 0; i < rigsMiradas.Length; i++)
            {
                if (rigsMiradas[i] != null)
                    rigsMiradas[i].weight = Mathf.Lerp(pesosIniciales[i], pesoObjetivo, t);
            }
            yield return null;
        }
    }

    IEnumerator RutinaFinAplausos()
    {
        yield return new WaitForSeconds(7f); // Esperamos 7 segundos exactos

        // Se vuelven a sentar
        foreach (Animator anim in animadoresClase)
        {
            if (anim != null) anim.SetTrigger("Sentarse");
        }

        // El audio se apaga como de película
        if (audioAplausos != null)
        {
            float volInicial = audioAplausos.volume;
            while (audioAplausos.volume > 0)
            {
                audioAplausos.volume -= volInicial * Time.deltaTime;
                yield return null;
            }
            audioAplausos.Stop();
            audioAplausos.volume = volInicial;
        }

        bloqueado = false; // Quita el candado maestro, ya pueden volver a usar el verde
    }

    void SetMiradasWeight(float p)
    {
        foreach (Rig r in rigsMiradas) if (r != null) r.weight = p;
    }
}