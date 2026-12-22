using UnityEngine;

/// <summary>
/// Estación 5 · Genera sonidos por código con AudioClip.Create (el proyecto no tiene clips).
/// Un AudioClip es una lista de muestras entre -1 y 1: 44 100 por segundo.
/// </summary>
public static class GeneradorTonos
{
    const int MuestrasPorSegundo = 44100;

    static AudioClip toc;

    /// <summary>
    /// Pitido en bucle. Con armónicos para que sea más fácil de localizar que un seno puro.
    /// Continuo: 1 s con frecuencias enteras → número entero de ciclos, el bucle no hace «clic».
    /// Intermitente: 0,15 s de pitido y 0,45 s de silencio.
    /// </summary>
    public static AudioClip Pitido(float frecuencia, bool intermitente)
    {
        float duracion = intermitente ? 0.6f : 1f;
        int n = Mathf.RoundToInt(MuestrasPorSegundo * duracion);
        var datos = new float[n];

        for (int i = 0; i < n; i++)
        {
            float t = (float)i / MuestrasPorSegundo;
            float onda = Mathf.Sin(2 * Mathf.PI * frecuencia * t)
                       + 0.35f * Mathf.Sin(2 * Mathf.PI * frecuencia * 2 * t)
                       + 0.15f * Mathf.Sin(2 * Mathf.PI * frecuencia * 3 * t);
            onda /= 1.5f;

            float volumen;
            if (intermitente)
                volumen = t < 0.15f ? Envolvente(t, 0.15f) : 0f;
            else
                volumen = 0.75f + 0.25f * Mathf.Sin(2 * Mathf.PI * 2f * t);   // ligero trémolo (2 Hz)

            datos[i] = 0.6f * volumen * onda;
        }

        string nombre = $"Pitido_{frecuencia}Hz{(intermitente ? "_intermitente" : "")}";
        var clip = AudioClip.Create(nombre, n, 1, MuestrasPorSegundo, false);
        clip.SetData(datos, 0);
        return clip;
    }

    /// <summary>«Toc» corto para los impactos: un golpe grave que se apaga rápido + un poco de ruido.</summary>
    public static AudioClip Toc()
    {
        if (toc != null) return toc;   // se comparte entre todos los objetos

        int n = Mathf.RoundToInt(MuestrasPorSegundo * 0.12f);
        var datos = new float[n];
        var azar = new System.Random(7);
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / MuestrasPorSegundo;
            float golpe = Mathf.Sin(2 * Mathf.PI * 180f * t) * Mathf.Exp(-t * 45f);
            float ruido = ((float)azar.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 120f);
            datos[i] = 0.8f * golpe + 0.3f * ruido;
        }

        toc = AudioClip.Create("Toc", n, 1, MuestrasPorSegundo, false);
        toc.SetData(datos, 0);
        return toc;
    }

    // Sube y baja en 5 ms al principio y al final para evitar chasquidos.
    static float Envolvente(float t, float duracion)
    {
        const float rampa = 0.005f;
        return Mathf.Clamp01(Mathf.Min(t / rampa, (duracion - t) / rampa));
    }
}
