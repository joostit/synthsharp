using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
    public class Synth
    {
		public SynthSettings settings;

		private WaveOut waveOut;
		private SynthWaveProvider waveProvider;

		private ControllerParams currentControls = new ControllerParams();
		private ControllerParams previousControls = new ControllerParams();

		private System.Threading.Timer updateTimer;

		Stopwatch qWatch = new Stopwatch();
		double qKey;

		public Synth()
		{
			settings = new SynthSettings();
		}

		public void init()
		{
			SynthWaveProvider sin1 = new SineSynthProvider();
			SynthWaveProvider sin2 = new SineSynthProvider();
			SynthWaveProvider sin3 = new SineSynthProvider();
			SynthWaveProvider sin4 = new SineSynthProvider();
			SynthWaveProvider sin5 = new SineSynthProvider();
			SynthWaveProvider saw1 = new SawSynthProvider();
			SynthWaveProvider saw2 = new SineSynthProvider();
			List<SynthWaveProvider> oscs = new List<SynthWaveProvider>();

			oscs.Add(sin1);
			oscs.Add(sin2);
			oscs.Add(sin3);
			oscs.Add(sin4);
			oscs.Add(sin5);
			oscs.Add(saw1);
			oscs.Add(saw2);

			OscMixerSynthProvider mixer = new OscMixerSynthProvider(oscs);

			mixer.setMix(1, 0.8f);
			mixer.shiftcents[1] = 5;
			mixer.frequencyFactor[1] = 2;

			mixer.setMix(2, 0.7f);
			mixer.shiftcents[2] = 10;
			mixer.frequencyFactor[2] = 3;

			mixer.setMix(3, 0.5f);
			mixer.shiftcents[3] = 8;
			mixer.frequencyFactor[3] = 4f;

			mixer.setMix(4, 0.4f);
			mixer.shiftcents[4] = 15;
			mixer.frequencyFactor[4] = 5f;


			mixer.setMix(5, 0f);
			mixer.shiftcents[5] = 0;
			mixer.frequencyFactor[5] = 0.5f;

			mixer.setMix(6, 0.01f);
			mixer.shiftcents[6] = 5;
			mixer.frequencyFactor[6] = 1f;

			waveProvider = mixer;
			waveProvider.SetWaveFormat(48000, 1);
			waveProvider.Frequency = 1000;
			waveProvider.Amplitude = 0.25f;
			waveOut = new WaveOut();
			waveOut.NumberOfBuffers = 2;
			waveOut.DesiredLatency = 100;
			waveOut.Init(waveProvider);

			updateTimer = new System.Threading.Timer(updateCallback, null, 500, 10);
		}


		public void updateCallback(object na)
		{
			ControllerParams correctedControls = getCorrectedControllParams();

			waveProvider.Amplitude = correctedControls.Amplitude;
			waveProvider.Frequency = keyToFrequency(correctedControls.Key);

			if ((waveOut.PlaybackState == PlaybackState.Playing) && !correctedControls.Enabled) waveOut.Stop();
			if ((waveOut.PlaybackState != PlaybackState.Playing) && correctedControls.Enabled) waveOut.Play();

			copyNewToOldControlState(correctedControls);
		}



		private ControllerParams getCorrectedControllParams()
		{
			ControllerParams ctrl = new ControllerParams();

			ctrl.Enabled = currentControls.Enabled;
			ctrl.Amplitude = currentControls.Amplitude;

			// Snap key to whole note
			if (!previousControls.Enabled && currentControls.Enabled && settings.Quantization)
			{
				ctrl.Key = Math.Round(currentControls.Key);
				qWatch.Restart();
				qKey = ctrl.Key;
			}
			else
			{
				double qTime = qWatch.ElapsedMilliseconds;
				if ((qTime < settings.QuantizationTime) && settings.Quantization)
				{
					double difference = currentControls.Key - previousControls.Key;
					double correction = (settings.QuantizationTime - qTime) * (difference / settings.QuantizationTime);
					ctrl.Key = currentControls.Key - correction;
				}
				else
				{
					ctrl.Key = currentControls.Key;
				}
			}

			return ctrl;
		}




		private void copyNewToOldControlState(ControllerParams newCtrl )
		{
			previousControls.Amplitude = newCtrl.Amplitude;
			previousControls.Enabled = newCtrl.Enabled;
			previousControls.Key = newCtrl.Key;
		}


		public void updateOutput(Boolean enabled, double amplitude, double key )
		{
			currentControls.Key = key;
			currentControls.Amplitude = (float) amplitude;
			currentControls.Enabled = enabled;
		}


		/// <summary>
		/// Converts the key to an audio frequency
		/// </summary>
		/// <param name="key">The key. Lowest A = 0</param>
		/// <returns></returns>
		private float keyToFrequency(double key)
		{
			float retVal = 0;
			retVal = (float)(Math.Pow(2, ((key - 48) / 12.0)) * 440.0);	// Note that the a' is the 48th key instead of 49th, because the index is zero based
			return retVal;
		}

    }
}
