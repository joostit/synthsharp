using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib.Interfaces
{
	public interface ITriggerableSource
	{
		void NoteOn(float key);
		void NoteOff();
		void ChangeKey(float newKey);
	}
}
