using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	class SawSynthProvider : SynthWaveProviderBase
	{
		double lastAmplitude = 0;
		double sawPosition = 0;

		// Current Phase value (always in linear range). 
		double currentPhase = 0;

		// constant to convert from frequency to phase 
		double alpha;

		double currentAmplitude = 0;

		public SawSynthProvider()
		{
			Frequency = 1000;
			Amplitude = 0.25f; // let's not hurt our ears  
			alpha = 2 * Math.PI / WaveFormat.SampleRate;
			currentAmplitude = Amplitude;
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
			double retVal = 0;
			// wrap the phase around, to reduce quantization effects 
			if (currentPhase > Math.PI)
			{
				currentPhase -= 2 * Math.PI;

				if (lastAmplitude != Amplitude)
				{
					currentAmplitude = Amplitude;
				}
			}
			lastAmplitude = currentAmplitude;

			sawPosition = currentPhase / 2 * Math.PI;

			retVal = (float)(currentAmplitude * ((sawPosition * 2) - 1));
			currentPhase += alpha * Frequency;
			return retVal;
		}

	}
}
