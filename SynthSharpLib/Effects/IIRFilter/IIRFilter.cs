using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib.Effects.IIRFilter
{
	class IIRFilter : IAudioEffect, INotifyPropertyChanged
	{
		public System.Windows.Controls.UserControl getGui()
		{
			throw new NotImplementedException();
		}

		public void assignAudioSource(IAudioSource source)
		{
			throw new NotImplementedException();
		}

		public double getNextSample()
		{
			throw new NotImplementedException();
		}

		public event PropertyChangedEventHandler PropertyChanged;
	}
}
