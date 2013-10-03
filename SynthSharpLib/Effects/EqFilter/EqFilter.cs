using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace SynthSharpLib.Effects.EqFilter
{
	class EqFilter : IAudioEffect
	{

		public string Name
		{
			get
			{
				return "Equalizer";
			}
		}

		double z1;
		double z2;

		private IAudioSource source;

		private EqualizerSettings settings = new EqualizerSettings();

		private int fs = 44100;

		public int Fs
		{
			get
			{
				return fs;
			}
			set
			{
				fs = value;
				raisePropertyChanged("Fs");
			}
		}

		public EqualizerSettings Settings
		{
			get
			{
				return settings;
			}
		}

		private BiquadCoefficients coeffs = new BiquadCoefficients();

		public System.Windows.Controls.UserControl getGui()
		{
			ParametricFilterGui gui = new ParametricFilterGui();
			gui.DataContext = this.settings;
			return gui;
		}

		public void assignAudioSource(IAudioSource source)
		{
			this.source = source;
			settings.PropertyChanged+=settings_PropertyChanged;
		}

		void settings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (settings.Enabled)
			{
				coeffs = BiquadCalculator.getCoefficients(fs, settings);
			}
			else
			{
				coeffs = new BiquadCoefficients(); // passtrough by default;
			}
		}

		public double getNextSample()
		{
			float clean = (float)source.getNextSample();
			float filtered = filter(clean);
			return filtered;
		}

		public event PropertyChangedEventHandler PropertyChanged;

		private void raisePropertyChanged(string name)
		{
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs(name));
			}
		}


		/// <summary>
		/// Applies a filter using a direct form 2 biquad.
		/// </summary>
		/// <param name="inputSample"></param>
		private float filter(float input)
		{
			double output = input * coeffs.a0 + z1;
			z1 = input * coeffs.a1 + z2 - coeffs.b1 * output;
			z2 = input * coeffs.a2 - coeffs.b2 * output;
			return (float)output;
		}

	}
}
