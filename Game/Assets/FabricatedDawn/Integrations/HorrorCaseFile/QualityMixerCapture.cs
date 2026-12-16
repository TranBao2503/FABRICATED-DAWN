using System.Collections.Concurrent;
using UnityEngine;

namespace FabricatedDawn.CaseFile
{
    [DisallowMultipleComponent]
    public sealed class QualityMixerCapture : MonoBehaviour
    {
        public static bool Recording;
        public static readonly ConcurrentQueue<short[]> Blocks = new();

        private void OnAudioFilterRead(float[] data, int channels)
        {
            if (!Recording) return;
            var buffer = new short[data.Length / channels];
            for (int frame = 0; frame < buffer.Length; frame++)
            {
                float value = 0;
                for (int channel = 0; channel < channels; channel++) value += data[frame * channels + channel];
                buffer[frame] = (short)(System.Math.Clamp(value / channels, -1f, 1f) * short.MaxValue);
            }
            Blocks.Enqueue(buffer);
        }
    }
}
