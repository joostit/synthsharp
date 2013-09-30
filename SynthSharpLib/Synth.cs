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
		public OscMixerSynthProvider Mixer { get; private set; }

		public SynthSettings settings;

		private IWavePlayer outputDriver;
		private SynthWaveProviderBase waveProvider;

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
			SynthWaveProviderBase sin1 = new SineSynthProvider();
			SynthWaveProviderBase sin2 = new SineSynthProvider();
			SynthWaveProviderBase sin3 = new SineSynthProvider();
			SynthWaveProviderBase sin4 = new SineSynthProvider();
			SynthWaveProviderBase sin5 = new SineSynthProvider();
			SynthWaveProviderBase saw1 = new SawSynthProvider();
			SynthWaveProviderBase saw2 = new SineSynthProvider();
			List<SynthWaveProviderBase> oscs = new List<SynthWaveProviderBase>();

			oscs.Add(sin1);
			oscs.Add(sin2);
			oscs.Add(sin3);
			oscs.Add(sin4);
			oscs.Add(sin5);
			oscs.Add(saw1);
			oscs.Add(saw2);

			Mixer = new OscMixerSynthProvider();
			
			OscillatorSettings sets;

			sets = new OscillatorSettings();
			sets.Amplitude = 1f;
			sets.PitchShiftCents = 0;
			sets.PitchShiftNotes = 0;
			sets.Waveform = Waveforms.Sine;
			Mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .9f;
			sets.PitchShiftCents = 0;
			sets.PitchShiftNotes = 12;
			sets.Waveform = Waveforms.Sine;
			Mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .7f;
			sets.PitchShiftCents = 10;
			sets.PitchShiftNotes = 24;
			sets.Waveform = Waveforms.Sine;
			Mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .5f;
			sets.PitchShiftCents = 8;
			sets.PitchShiftNotes = 36;
			sets.Waveform = Waveforms.Sine;
			Mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .4f;
			sets.PitchShiftCents = 15;
			sets.PitchShiftNotes = 48;
			sets.Waveform = Waveforms.Sine;
			Mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .01f;
			sets.PitchShiftCents = 5;
			sets.PitchShiftNotes = 5;
			sets.Waveform = Waveforms.Sine;
			Mixer.AddOscillator(sets);

			waveProvider = Mixer;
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
			
			waveProvider.Key = (float) correctedControls.Key;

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
