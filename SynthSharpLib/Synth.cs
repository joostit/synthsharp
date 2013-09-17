using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
    public class Synth
    {
		private WaveOut waveOut;
		private SineSynthProvider sineWaveProvider;

		public void init()
		{
			sineWaveProvider = new SineSynthProvider();
			sineWaveProvider.SetWaveFormat(16000, 1); // 16kHz mono
			sineWaveProvider.Frequency = 1000;
			sineWaveProvider.Amplitude = 0.25f;
			waveOut = new WaveOut();
			waveOut.NumberOfBuffers = 2;
			waveOut.Init(sineWaveProvider);
		}


		public void updateOutput(Boolean enabled, double amplitude, double frequency)
		{
			if (enabled)
			{
				sineWaveProvider.Frequency = (float) frequency;
				sineWaveProvider.Amplitude = (float) amplitude;
				if (waveOut.PlaybackState != PlaybackState.Playing) waveOut.Play();
			}
			else
			{
				waveOut.Stop();
			}
		}

    }
}
