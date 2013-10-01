using NAudio.Wave;
using SynthSharpLib.Effects;
using SynthSharpLib.Effects.Distortion;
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
		public AudioMapper AudioMapper { get; private set; }

		public OscMixerSynthProvider Mixer { get; private set; }

		public SynthSettings settings;
		
		private AudioSourceBase waveProvider;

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
			AudioMapper = new AudioMapper();

			Mixer = initOscillator();

			waveProvider = Mixer;
			waveProvider.SetWaveFormat(48000, 1);
			waveProvider.Frequency = 1000;
			waveProvider.Amplitude = 0f;

			DistortionEffect distortion = new DistortionEffect();
			distortion.Gain = 4;

			AudioMapper.addToChain(Mixer);
			AudioMapper.addToChain(distortion);

			AudioMapper.initAudio();

			updateTimer = new System.Threading.Timer(updateCallback, null, 500, 10);
		}


		private OscMixerSynthProvider initOscillator()
		{
			OscMixerSynthProvider mixer = new OscMixerSynthProvider();

			OscillatorSettings sets;

			sets = new OscillatorSettings();
			sets.Amplitude = 1f;
			sets.PitchShiftCents = 0;
			sets.PitchShiftNotes = 0;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .9f;
			sets.PitchShiftCents = 0;
			sets.PitchShiftNotes = 12;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .7f;
			sets.PitchShiftCents = 10;
			sets.PitchShiftNotes = 24;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .5f;
			sets.PitchShiftCents = 8;
			sets.PitchShiftNotes = 36;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .4f;
			sets.PitchShiftCents = 15;
			sets.PitchShiftNotes = 48;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .01f;
			sets.PitchShiftCents = 5;
			sets.PitchShiftNotes = 5;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);
			return mixer;
		}

		public void updateCallback(object na)
		{
			ControllerParams correctedControls = getCorrectedControllParams();
			
			waveProvider.Key = (float) correctedControls.Key;

			if (!correctedControls.Enabled)
			{
				waveProvider.Amplitude = 0.0000000001f;
				waveProvider.Enabled = false;
			}
			else
			{
				waveProvider.Amplitude = correctedControls.Amplitude;
				waveProvider.Enabled = true;
			}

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
			AudioMapper.Dispose();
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
