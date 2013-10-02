using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	public interface IMidiTarget
	{
		void noteChange(float oldKey, float newKey, float newAmplitude);
		void noteOn(float key, float amplitude);
		void noteOff(float key);

	}
}
