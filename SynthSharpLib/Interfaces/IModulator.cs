using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib.Envelope
{
	public interface IModulator : INotifyPropertyChanged
	{
		double getModulation();
		void noteOnTrigger();
		void noteOffTrigger();
	}
}
