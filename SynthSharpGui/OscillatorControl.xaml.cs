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
	/// Interaction logic for OscillatorControl.xaml
	/// </summary>
	public partial class OscillatorControl : UserControl
	{
		public OscillatorControl()
		{
			InitializeComponent();
		}

		public void setDataContext(object dc)
		{
			MainGrid.DataContext = dc;
		}

	}
}
