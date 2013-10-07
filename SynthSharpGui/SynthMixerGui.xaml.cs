using SynthSharpLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SynthSharpGui
{
	/// <summary>
	/// Interaction logic for SynthMixer.xaml
	/// </summary>
	public partial class SynthMixer : UserControl
	{
		public SynthMixer()
		{
			InitializeComponent();
		}

		public void initialize(Synth synthesizer)
		{
			Mixergrid.DataContext = synthesizer.Mixer;
			foreach (OscillatorSettings sets in synthesizer.Mixer.Oscillators.Keys)
			{
				OscillatorControl ctrl = new OscillatorControl();
				ctrl.setDataContext(sets);
				ctrl.Height = 300;
				OscStack.Children.Add(ctrl);
			}
		}

	}
}
