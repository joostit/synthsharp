using SynthSharpLib;
using SynthSharpLib.Effects.EqFilter;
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
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{

		private Synth synth;
		
		public MainWindow()
		{
			InitializeComponent();

			synth = new Synth();

			SettingsGroup.DataContext = keyPanel;
			synth.init();


			SynthSettingsPanel.initialize(synth);
			effectSettingsPanel.initialize(synth);
			keyPanel.setSynth(synth);

			
		}

		private void Window_Loaded_1(object sender, RoutedEventArgs e)
		{
			
		}


		private void Window_SizeChanged_1(object sender, SizeChangedEventArgs e)
		{
			
		}

		private void Window_Closing_1(object sender, System.ComponentModel.CancelEventArgs e)
		{
			synth.Dispose();
		}

	

	}
}
