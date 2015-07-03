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
using SynthSharpLib.Effects;

namespace SynthSharpGuiControls.Effects
{
    /// <summary>
    /// Interaction logic for ChorusEffectGui.xaml
    /// </summary>
    public partial class ChorusEffectGui : UserControl
	{
		public ChorusEffectGui()
		{
			InitializeComponent();
		}

		public ChorusEffectGui(ChorusEffect effect)
		{
			InitializeComponent();
			this.DataContext = effect;
		}
	}
}
