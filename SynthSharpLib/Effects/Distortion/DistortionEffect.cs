using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace SynthSharpLib.Effects.Distortion
{
	public class DistortionEffect : IAudioEffect, INotifyPropertyChanged
	{
		private IAudioSource source;
		private double gain = 1;
		private double hardness = 1;

		public string Name
		{
			get
			{
				return "Distortion";
			}
		}

		private Boolean enabled = true;

		public Boolean Enabled
		{
			get
			{
				return enabled;
			}
			set
			{
				enabled = value;
				raisePropertyChanged("Enabled");
			}
		}

		private int cascade = 1;

		public int Cascade
		{
			get
			{
				return cascade;
			}
			set
			{
				cascade = value;
				raisePropertyChanged("Cascade");
			}
		}

		public double Hardness
		{
			get
			{
				return hardness;
			}
			set
			{
				hardness = value;
				raisePropertyChanged("Hardness");
			}
		}

		public double Gain
		{
			get
			{
				return gain;
			}
			set
			{
				gain = value;
				raisePropertyChanged("Gain");
			}
		}

		public DistortionEffect()
		{
			gain = 1;
			hardness = 1;
		}

		public void assignAudioSource(IAudioSource source)
		{
			this.source = source;
		}

		public double getNextSample()
		{
			double val = source.getNextSample();
			double result = val;

			if (enabled)
			{
				for (int i = 0; i < cascade; i++)
				{
					result = softClip(result);
					result = Math.Tanh(gain * result);
				}
			}
			return result;
		}



		public double softClip(double input)
		{
			double th = 1.0 / 3.0;
			double output = 0.0;

			double absIn = Math.Abs(input);
			if (absIn < th)
			{
				output = (input * 2);
			}
			else if (absIn < 2 * th)
			{
				if (input > 0) output = (3 - (2 - input * 3) * (2 - input * 3)) / 3;
				else if (input < 0) output = -(3 - (2 - absIn * 3) * (2 - absIn * 3)) / 3;
			}
			else if (absIn >= 2 * th)
			{
				if (input > 0) output = 1;
				else if (input < 0) output = -1;
			}

			return output;
		}
 


		public event PropertyChangedEventHandler PropertyChanged;

		private void raisePropertyChanged(string name)
		{
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs(name));
			}
		}
	}
}
