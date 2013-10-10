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

		public const int SampleFrequency = 44100;

		public AudioMapper AudioPath { get; private set; }

		public OscMixerSynthProvider Mixer { get; private set; }
		
		private AudioSourceBase waveProvider;

		public Synth()
		{
		}

		public void init()
		{
			AudioPath = new AudioMapper();

			Mixer = initOscillator();

			waveProvider = Mixer;
			waveProvider.SetWaveFormat(Synth.SampleFrequency, 1);
			waveProvider.Frequency = 880;
			waveProvider.Amplitude = 0f;
			

			DistortionEffect distortion = new DistortionEffect();
			distortion.Gain = 4;
			distortion.Enabled = false;

			EqFilter preEq = new EqFilter();
			preEq.Settings.Enabled = true;
			preEq.Settings.F = 1800;
			preEq.Settings.Q = 0.707f;
			preEq.Settings.Gain = -80;
			preEq.Settings.Type = FilterTypes.LowPass;
			preEq.Settings.Enabled = false;


			EqFilter postEq = new EqFilter();

			postEq.Settings.Type = FilterTypes.Peak;
			postEq.Settings.F = 440;
			postEq.Settings.Gain = 0;
			postEq.Settings.Q = 10;//0.707f;
			postEq.Settings.Enabled = false;

			EnvelopeEffect envelope = new EnvelopeEffect();

			ChorusEffect chorus = new ChorusEffect();

			AudioPath.addToChain(Mixer);
			AudioPath.addToChain(preEq);
			AudioPath.addToChain(distortion);
			AudioPath.addToChain(postEq);
			AudioPath.addToChain(envelope);
			AudioPath.addToChain(chorus);

			Mixer.Amplitude = 1;
			AudioPath.initAudio();
		}


		private OscMixerSynthProvider initOscillator()
		{
			OscMixerSynthProvider mixer = new OscMixerSynthProvider();

			mixer.Amplitude = 0.000000001f;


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
			AudioPath.Dispose();
		}

		public void noteOn(float key, float amplitude)
		{
			//waveProvider.Amplitude = amplitude;
			//waveProvider.Key = key;
			//waveProvider.NoteOn(key);
			AudioPath.noteOn(key);
			//waveProvider.Enabled = true;
		}

		public void noteChange(float oldKey, float newKey, float newAmplitude)
		{
			//waveProvider.Amplitude = newAmplitude;
			//waveProvider.Key = newKey;
			AudioPath.noteChange(newKey);
			//waveProvider.Enabled = true;
		}

		public void noteOff(float key)
		{
			AudioPath.noteOff();
		}
	}
}
