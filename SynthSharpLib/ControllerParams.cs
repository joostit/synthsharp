using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	public class ControllerParams
	{

		public double Key { get; set; }

		public float Amplitude { get; set; }

		public Boolean Enabled { get; set; }

		public ControllerParams()
		{
			Key = 0;
			Amplitude = 0;
			Enabled = false;
		}
	}
}
