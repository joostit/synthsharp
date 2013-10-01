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
	/// Interaction logic for EffectSettingsPanel.xaml
	/// </summary>
	public partial class EffectSettingsPanel : UserControl
	{
		public EffectSettingsPanel()
		{
			InitializeComponent();
		}


		public void initialize(Synth synthesizer)
		{
			foreach (IAudioSource element in synthesizer.AudioMapper.AudioChain)
			{
				IAudioEffect effect = element as IAudioEffect;

				if (effect == null) continue;

				UserControl ctrl = effect.getGui();
				effectsStack.Children.Add(ctrl);
			}
		}

	}
}
