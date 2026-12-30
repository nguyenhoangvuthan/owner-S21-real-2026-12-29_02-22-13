using UnityEngine;

namespace SevenKeys
{
    // Tiếng chuông cơ học, phát tại chỗ để camera ở đâu cũng nghe được.
    [RequireComponent(typeof(AudioSource))]
    public class AlarmBell : MonoBehaviour
    {
        AudioClip bell;

        public void Ring()
        {
            const int rate = 44100;
            var samples = new float[rate * 3];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (i % (rate / 2)) / (float)rate;
                float phase = 2 * Mathf.PI * t;
                float impact = Mathf.Min(t * 500, 1) * Mathf.Exp(-7 * t);
                samples[i] = impact * (.39f * Mathf.Sin(880 * phase)
                    + .23f * Mathf.Sin(1366 * phase) + .12f * Mathf.Sin(2390 * phase));
            }
            bell = AudioClip.Create("Exit Alarm", samples.Length, 1, rate, false);
            bell.SetData(samples, 0);
            var source = GetComponent<AudioSource>();
            source.spatialBlend = 0;
            source.clip = bell;
            source.Play();
        }

        void OnDestroy()
        {
            if (bell) Destroy(bell);
        }
    }
}
