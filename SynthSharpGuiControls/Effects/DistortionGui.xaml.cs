using SynthSharpLib.Effects.Distortion;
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

namespace SynthSharpGuiControls.Effects
{
	/// <summary>
	/// Interaction logic for DistortionGui.xaml
	/// </summary>
	public partial class DistortionGui : UserControl
	{
		public DistortionGui()
		{
			InitializeComponent();
		}

		public DistortionGui(DistortionEffect effect)
		{
			InitializeComponent();
			this.DataContext = effect;
		}
	}
}
