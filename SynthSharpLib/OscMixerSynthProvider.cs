using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	class OscMixerSynthProvider : SynthWaveProvider
	{

		public int[] shiftcents;

		private List<SynthWaveProvider> oscillators;
		
		private float[] mixer;

		public float[] frequencyFactor;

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
					for (int i = 0; i < oscillators.Count; i++)
					{
						SynthWaveProvider osc = oscillators[i];
						osc.Frequency = calculateShiftCents(value * frequencyFactor[i], shiftcents[i]);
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

		public void setMix(int index, float mix)
		{
			mixer[index] = mix;
			updateMixer();
		}


		private void updateMixer()
		{
			float totalMix = 0;
			for (int i = 0; i < mixer.Length; i++)
			{
				totalMix += mixer[i];
			}

			for (int i = 0; i < oscillators.Count; i++)
			{
				oscillators[i].Amplitude = amplitude * (mixer[i] / totalMix);
			}
		}


		public OscMixerSynthProvider(IEnumerable<SynthWaveProvider> synthProviders)
		{
			oscillators = new List<SynthWaveProvider>(synthProviders);
			mixer = new float[oscillators.Count];
			for (int i = 0; i < mixer.Length; i++)
			{
				mixer[i] = 1;
			}

			frequencyFactor = new float[oscillators.Count];
			for (int i = 0; i < frequencyFactor.Length; i++)
			{
				frequencyFactor[i] = 1;
			}

			shiftcents = new int[oscillators.Count];
			for (int i = 0; i < frequencyFactor.Length; i++)
			{
				shiftcents[i] = 0;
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
				buffer[iBuff] = (float)createNextSample();
			}
			return sampleCount;
		}

		public override double createNextSample()
		{
			double retval = 0;

			for (int i = 0; i < oscillators.Count; i++)
			{
				SynthWaveProvider osc = oscillators[i];
				retval += osc.createNextSample();
			}

			return retval;
		}

	}
}
