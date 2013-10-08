using SynthSharpLib.Envelope;
using SynthSharpLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib.Effects
{
	public class EnvelopeEffect : IAudioEffect, ITriggerableSource
	{
		private int lastSign = 1;

		private IModulator modulator;

		private IAudioSource source;

		private double currentAmplitudeModulation = 0;

		public BasicEnvelopeProvider EnvelopeProvider
		{
			get
			{
				return (BasicEnvelopeProvider) modulator;
			}
		}

		public string Name
		{
			get
			{
				return "Envelope filter";
			}
		}

		public EnvelopeEffect()
		{
			modulator = new BasicEnvelopeProvider();
		}

		public void assignAudioSource(IAudioSource source)
		{
			this.source = source;
		}

		public double getNextSample()
		{
			double sample = source.getNextSample();

			int sign = Math.Sign(sample);
			if (lastSign < sign)	// zero transition to positive only
			{
				currentAmplitudeModulation = modulator.getModulation();
			}
			lastSign = sign;

			return sample * currentAmplitudeModulation;
		}

		public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

		private void raisePropertyChanged(string name)
		{

			if (PropertyChanged != null)
			{
				PropertyChanged(this, new System.ComponentModel.PropertyChangedEventArgs(name));
			}
		}


		public void NoteOn(float key)
		{
			modulator.noteOnTrigger();
		}

		public void NoteOff()
		{
			modulator.noteOffTrigger();
		}

		public void ChangeKey(float key)
		{

		}
	}
}
