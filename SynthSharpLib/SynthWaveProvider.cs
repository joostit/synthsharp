using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	public abstract class SynthWaveProvider : WaveProvider32
	{
		public virtual float Frequency { get; set; }
		public virtual float Amplitude { get; set; }

		public abstract double createNextSample();

	}
}
