using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	public interface IMidiTarget
	{

		void noteOn(float key, float amplitude);
		void noteOff(float key);

	}
}
