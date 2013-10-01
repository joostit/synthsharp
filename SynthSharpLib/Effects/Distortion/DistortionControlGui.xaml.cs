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

namespace SynthSharpLib.Effects.Distortion
{

	

	/// <summary>
	/// Interaction logic for DistortionControlGui.xaml
	/// </summary>
	public partial class DistortionControlGui : UserControl
	{
		public DistortionControlGui()
		{
			InitializeComponent();
		}


		public void setDistortionEffect(DistortionEffect effect)
		{
			this.DataContext = effect;
		}

	}
}
