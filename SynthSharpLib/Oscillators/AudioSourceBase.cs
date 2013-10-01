using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	public abstract class AudioSourceBase : WaveProvider32, IAudioSource
	{

		public virtual Boolean Enabled { get; set; }
		public virtual float Frequency { get; set; }
		public virtual float Amplitude { get; set; }

		public abstract double getNextSample();
		public virtual float Key { get; set; }


		/// <summary>
		/// Converts the key to an audio frequency
		/// </summary>
		/// <param name="key">The key. Lowest A = 0</param>
		/// <returns></returns>
		protected float keyToFrequency(double key)
		{
			float retVal = 0;
			retVal = (float)(Math.Pow(2, ((key - 48) / 12.0)) * 440.0);	// Note that the a' is the 48th key instead of 49th, because the index is zero based
			return retVal;
		}



	}
}
