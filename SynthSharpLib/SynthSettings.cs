using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	public class SynthSettings : INotifyPropertyChanged
	{
		private bool quantization = true;
		public Boolean Quantization
		{
			get
			{
				return quantization;
			}
			set
			{
				quantization = value;
				raisePropertyChanged("Quantization");
			}
		}

		private int quantizationTime = 2000;

		public int QuantizationTime
		{
			get
			{
				return quantizationTime;
			}
			set
			{
				quantizationTime = value;
				raisePropertyChanged("QuantizationTime");
			}
		}


		private void raisePropertyChanged(string name)
		{
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs(name));
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;
	}
}
