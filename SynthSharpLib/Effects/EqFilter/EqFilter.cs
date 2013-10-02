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


		private float[] x = new float[3];
		private float[] y = new float[3];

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
		/// Applies a filter using a direct form 1 biquad. All coefficients should be prenormalized (divided by) with a0
		/// </summary>
		/// <param name="inputSample"></param>
		private float filter(float inputSample)
		{
			// First shift the state buffers
			x[2] = x[1];
			x[1] = x[0];
			x[0] = inputSample;

			y[2] = y[1];
			y[1] = y[0];

			// Calculate
			y[0] = coeffs.b0 * x[0] + coeffs.b1 * x[1] + coeffs.b2 * x[2] - coeffs.a1 * y[1] - coeffs.a2 * y[2];

			return y[0];
		}

	}
}
