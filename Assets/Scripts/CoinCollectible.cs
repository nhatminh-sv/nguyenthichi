
using UnityEngine;

public class CoinCollectible : MonoBehaviour
{
    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.GetComponent<PlayerController>())
            return;

        collected = true;

        RunnerGameManager.I?.AddCoin();
        CoinSound.Play();

        Destroy(gameObject);
    }
}

public static class CoinSound
{
    private static AudioSource source;
    private static AudioClip clip;

    public static void Play()
    {
        if (clip == null) clip = CreateClip();

        if (source == null)
        {
            GameObject go = new GameObject("Coin Pickup Audio");
            Object.DontDestroyOnLoad(go);

            source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
        }

        source.PlayOneShot(clip);
    }

    private static AudioClip CreateClip()
    {
        const int rate = 44100;
        int count = (int)(rate * 0.35f);
        float[] samples = new float[count];

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float envelope = Mathf.Exp(-10f * t);

            float tone1 = Mathf.Sin(
                2f * Mathf.PI * 1500f * t
            );

            float tone2 = Mathf.Sin(
                2f * Mathf.PI * 2100f * Mathf.Max(0, t - 0.07f)
            );

            samples[i] = (tone1 * 0.2f + tone2 * 0.15f) * envelope;
        }

        AudioClip audioClip = AudioClip.Create(
            "Coin_Ting", count, 1, rate, false
        );

        audioClip.SetData(samples, 0);
        return audioClip;
    }
}
