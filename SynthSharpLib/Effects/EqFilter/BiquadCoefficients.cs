using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib.Effects.EqFilter
{
	public class BiquadCoefficients
	{

		public float b0 { get; set; }
		public float b1 { get; set; }
		public float b2 { get; set; }

		//public float a0 {get;set;}
		public float a1 { get; set; }
		public float a2 { get; set; }

		public BiquadCoefficients()
		{
			b0 = 1;
			b1 = 0;
			b2 = 0;

			//a0 = 1;
			a1 = 0;
			a2 = 0;

		}

	}
}
