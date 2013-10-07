using SynthSharpLib.Envelope;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	public class OscMixerSynthProvider : AudioSourceBase
	{

		private int lastSign = 1;

		//private IModulator amplitudeModulator;

		//private double currentAmplitudeModulation = 1;

		//public IModulator AmplitudeModulator
		//{
		//	get
		//	{
		//		return amplitudeModulator;
		//	}
		//	set
		//	{
		//		amplitudeModulator = value;
		//	}
		//}

		//public override void NoteOff()
		//{
		//	if (this.noteCurrentlyOn)
		//	{
		//		noteCurrentlyOn = false;
		//		if (amplitudeModulator != null)
		//		{
		//			amplitudeModulator.noteOffTrigger();
		//		}
		//	}
		//}

		public override void NoteOn(float key)
		{
			if (this.key != key)
			{
				this.key = key;
			}
			//if (!this.noteCurrentlyOn)
			//{
			//	noteCurrentlyOn = true;
			//	if (amplitudeModulator != null)
			//	{
			//		amplitudeModulator.noteOnTrigger();
			//	}
			//}
		}

		public Dictionary<OscillatorSettings, MultiwaveOsc> Oscillators { get; private set; }
	
		public override float Frequency
		{
			get
			{
				return base.Frequency;
			}
			set
			{
				if (value != base.Frequency)
				{
					base.Frequency = value;
					foreach (KeyValuePair<OscillatorSettings, MultiwaveOsc> kvp in Oscillators)
					{
						kvp.Value.Frequency = calculateShiftCents(value * kvp.Key.FrequencyFactor, kvp.Key.PitchShiftCents);
					}
				}
			}
		}

		private float amplitude = 0;

		public override float Amplitude
		{
			get
			{
				return amplitude;
			}
			set
			{
				if (value != base.Amplitude)
				{
					amplitude = value;
					updateMixer();
				}
			}
		}


		private void updateMixer()
		{
			float totalMix = 0;
			foreach (KeyValuePair<OscillatorSettings, MultiwaveOsc> kvp in Oscillators)
			{
				totalMix += kvp.Key.Amplitude;
			}

			foreach (KeyValuePair<OscillatorSettings, MultiwaveOsc> kvp in Oscillators)
			{
				kvp.Value.Amplitude = amplitude * (kvp.Key.Amplitude / totalMix);
			}
		}


		public OscMixerSynthProvider()
		{
			Oscillators = new Dictionary<OscillatorSettings, MultiwaveOsc>();
		}

		public void AddOscillator(OscillatorSettings settings)
		{
			MultiwaveOsc osc = new MultiwaveOsc();
			Oscillators.Add(settings, osc);
			settings.PropertyChanged += settings_PropertyChanged;
		}

		void settings_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			if (e.PropertyName.Equals("Amplitude"))
			{
				updateMixer();
			}

			if (e.PropertyName.Equals("Waveform"))
			{
				OscillatorSettings sets = (OscillatorSettings) sender;
				Oscillators[sets].CurrentWaveform = sets.Waveform;
			}
		}


		private float calculateShiftCents(float fStart, int cents)
		{
			float retVal = new float();
			retVal = (float)(fStart * Math.Pow(2, cents / 1200.0));
			return retVal;
		}

		public override int Read(float[] buffer, int offset, int sampleCount)
		{
			for (int iBuff = 0; iBuff < sampleCount; iBuff++)
			{
				buffer[iBuff] = (float)getNextSample();
			}
			return sampleCount;
		}

		public override double getNextSample()
		{
			double retval = 0;

			foreach (KeyValuePair<OscillatorSettings, MultiwaveOsc> kvp in Oscillators)
			{
				retval += kvp.Value.getNextSample();
			}

			int sign = Math.Sign(retval);
			if (sign != lastSign)	// zero transition
			{
				//if (amplitudeModulator != null)
				//{
				//	currentAmplitudeModulation = amplitudeModulator.getModulation();
				//}

			}

			lastSign = sign;

			//retval = retval * currentAmplitudeModulation;
			return retval;

		}

		private float key = 0;

		public override float Key
		{
			get
			{
				return key;
			}
			set
			{
				key = value;
				foreach (KeyValuePair<OscillatorSettings, MultiwaveOsc> kvp in Oscillators)
				{
					float resultKey = key + kvp.Key.PitchShiftNotes;
					float fKey = keyToFrequency(resultKey);
					kvp.Value.Frequency = fKey + calculateShiftCents(fKey * kvp.Key.FrequencyFactor, kvp.Key.PitchShiftCents);
				}
			}
		}
	}
}
