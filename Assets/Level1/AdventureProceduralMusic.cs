using UnityEngine;

public static class AdventureProceduralMusic
{
    private static AudioClip cachedClip;

    public static void Ensure(AudioSource source)
    {
        if (source == null) return;
        if (source.clip == null) source.clip = BuildClip();
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = Mathf.Clamp(source.volume <= 0f ? 0.18f : source.volume, 0.08f, 0.24f);
        source.playOnAwake = false;
    }

    private static AudioClip BuildClip()
    {
        if (cachedClip != null) return cachedClip;

        const int sampleRate = 44100;
        const int seconds = 16;
        const float beat = 0.5f;
        float[] melody = { 261.63f, 329.63f, 392.00f, 329.63f, 293.66f, 349.23f, 440.00f, 349.23f,
                           220.00f, 293.66f, 369.99f, 293.66f, 246.94f, 329.63f, 392.00f, 329.63f };
        var samples = new float[sampleRate * seconds];

        for (int i = 0; i < samples.Length; i++)
        {
            float time = i / (float)sampleRate;
            int noteIndex = Mathf.FloorToInt(time / beat) % melody.Length;
            float localTime = time % beat;
            float envelope = Mathf.Min(1f, localTime / 0.035f) * Mathf.Min(1f, (beat - localTime) / 0.08f);
            float fundamental = Mathf.Sin(2f * Mathf.PI * melody[noteIndex] * time);
            float overtone = Mathf.Sin(2f * Mathf.PI * melody[noteIndex] * 2f * time) * 0.18f;
            float pad = Mathf.Sin(2f * Mathf.PI * (melody[noteIndex] / 2f) * time) * 0.22f;
            samples[i] = (fundamental * 0.62f + overtone + pad) * envelope * 0.11f;
        }

        cachedClip = AudioClip.Create("Human Evolution Ambient Theme", samples.Length, 1, sampleRate, false);
        cachedClip.SetData(samples, 0);
        return cachedClip;
    }
}
