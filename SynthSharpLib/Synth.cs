using NAudio.Wave;
using SynthSharpLib.Effects;
using SynthSharpLib.Effects.Distortion;
using SynthSharpLib.Effects.EqFilter;
using SynthSharpLib.Envelope;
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
		
		private AudioSourceBase waveProvider;

		public Synth()
		{
		}

		public void init()
		{
			AudioMapper = new AudioMapper();

			Mixer = initOscillator();
			Mixer.AmplitudeModulator = new BasicEnvelopeProvider();

			waveProvider = Mixer;
			waveProvider.SetWaveFormat(44100, 1);
			waveProvider.Frequency = 880;
			waveProvider.Amplitude = 0f;
			

			DistortionEffect distortion = new DistortionEffect();
			distortion.Gain = 4;

			EqFilter filter = new EqFilter();

			filter.Settings.Type = FilterTypes.Peak;
			filter.Settings.F = 440;
			filter.Settings.Gain = 0;
			filter.Settings.Q = 10;//0.707f;

			AudioMapper.addToChain(Mixer);
			AudioMapper.addToChain(distortion);
			AudioMapper.addToChain(filter);

			AudioMapper.initAudio();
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
			sets.Amplitude = .0001f;
			sets.PitchShiftCents = 0;
			sets.PitchShiftNotes = 12;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .0001f;
			sets.PitchShiftCents = 10;
			sets.PitchShiftNotes = 24;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .0001f;
			sets.PitchShiftCents = 8;
			sets.PitchShiftNotes = 36;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .0001f;
			sets.PitchShiftCents = 15;
			sets.PitchShiftNotes = 48;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);

			sets = new OscillatorSettings();
			sets.Amplitude = .0001f;
			sets.PitchShiftCents = 5;
			sets.PitchShiftNotes = 5;
			sets.Waveform = Waveforms.Sine;
			mixer.AddOscillator(sets);
			return mixer;
		}
		

		public void Dispose()
		{
			AudioMapper.Dispose();
		}

		public void noteOn(float key, float amplitude)
		{
			waveProvider.Amplitude = amplitude;
			waveProvider.Key = key;
			waveProvider.Enabled = true;
		}

		public void noteChange(float oldKey, float newKey, float newAmplitude)
		{
			waveProvider.Amplitude = newAmplitude;
			waveProvider.Key = newKey;
			waveProvider.Enabled = true;
		}

		public void noteOff(float key)
		{
			waveProvider.Enabled = false;
		}
	}
}
