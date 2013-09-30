using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
    public class Synth : IDisposable, IMidiTarget
    {

		public SynthSettings settings;

		private IWavePlayer outputDriver;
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

			OscMixerSynthProvider mixer = new OscMixerSynthProvider();
			
			OscillatorSettings sets;

			sets = new OscillatorSettings();
			sets.Amplitude = 1f;
			sets.FrequencyFactor = 1;
			sets.PitchShift = 0;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .9f;
			sets.FrequencyFactor = 5;
			sets.PitchShift = 0;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .7f;
			sets.FrequencyFactor = 3;
			sets.PitchShift = 10;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .5f;
			sets.FrequencyFactor = 4;
			sets.PitchShift = 8;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .4f;
			sets.FrequencyFactor = 4;
			sets.PitchShift = 15;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .01f;
			sets.FrequencyFactor = 6;
			sets.PitchShift = 5;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			waveProvider = mixer;
			waveProvider.SetWaveFormat(48000, 1);
			waveProvider.Frequency = 1000;
			waveProvider.Amplitude = 0f;

			string[] AsioDrivers = NAudio.Wave.AsioOut.GetDriverNames();
			
			NAudio.Wave.AsioOut asioDriver = new AsioOut(0);
			//asioDriver.ShowControlPanel();
			
			outputDriver = asioDriver;
			
			//WaveOut waveout = new WaveOut();
			//waveout.NumberOfBuffers = 2;
			//waveout.DesiredLatency = 100;
			//outputDriver = waveout;

			outputDriver.Init(waveProvider);
			outputDriver.Play();
			updateTimer = new System.Threading.Timer(updateCallback, null, 500, 10);
		}


		public void updateCallback(object na)
		{
			ControllerParams correctedControls = getCorrectedControllParams();
			
			waveProvider.Frequency = keyToFrequency(correctedControls.Key);

			if (!correctedControls.Enabled) waveProvider.Amplitude = 0.000001f;
			else waveProvider.Amplitude = correctedControls.Amplitude;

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


		public void Dispose()
		{
			outputDriver.Dispose();
		}

		public void noteOn(float key, float amplitude)
		{
			currentControls.Key = key;
			currentControls.Amplitude = amplitude;
			currentControls.Enabled = true;
		}

		public void noteOff(float key)
		{
			currentControls.Enabled = false;
		}
	}
}
