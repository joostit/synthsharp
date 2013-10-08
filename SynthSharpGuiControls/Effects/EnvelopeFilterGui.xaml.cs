using SynthSharpLib.Effects;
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
	/// Interaction logic for EnvelopeFilterGui.xaml
	/// </summary>
	public partial class EnvelopeFilterGui : UserControl
	{
		public EnvelopeFilterGui()
		{
			InitializeComponent();
		}

		public EnvelopeFilterGui(EnvelopeEffect effect )
		{
			InitializeComponent();
			this.DataContext = effect.EnvelopeProvider;
		}
	}
}
