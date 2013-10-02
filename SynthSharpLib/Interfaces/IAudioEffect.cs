using SynthSharpLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace SynthSharpLib
{
	public interface IAudioEffect : IAudioSource, INotifyPropertyChanged
	{
		string Name { get; }

		UserControl getGui();

		void assignAudioSource(IAudioSource source);

	}
}
