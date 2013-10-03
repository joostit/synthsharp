using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib.Effects.EqFilter
{
	public class EqualizerSettings : INotifyPropertyChanged
	{

		private Boolean enabled = false;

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

		private FilterTypes type = FilterTypes.Peak;

		public FilterTypes Type
		{
			get
			{
				return type;
			}
			set
			{
				type = value;
				raisePropertyChanged("Type");
			}
		}

		private float f = 1000;

		public float F
		{
			get
			{
				return f;
			}
			set
			{
				f = value;
				raisePropertyChanged("F");
			}
		}

		private float gain = 0;

		public float Gain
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

		private float q = 0.707f;
		public float Q
		{
			get
			{
				return q;
			}
			set
			{
				q = value;
				raisePropertyChanged("Q");
			}
		}


		public EqualizerSettings()
		{
			Type = FilterTypes.Peak;
			F = 1000;
			gain = 0;
			Q = 1;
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
