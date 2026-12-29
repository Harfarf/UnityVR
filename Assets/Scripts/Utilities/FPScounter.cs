using UnityEngine;

public class FPScounter : MonoBehaviour
{
    const int N = 30;
    readonly float[] times = new float[N];
    int i;

    void Update()
    {
        times[i++ % N] = Time.unscaledDeltaTime;
    }

    public float GetFPS()
    {
        float media = 0;
        foreach (var t in times) media += t;
        if (media <= 0f) return 0f;
        return N / media;
    }

    public string GetFPSText()
    {
        return $"{GetFPS():0} FPS";
    }
}
