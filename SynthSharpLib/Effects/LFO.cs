using SynthSharpLib.Envelope;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib.Effects
{
	public class LFO : IModulator
	{

		private Stopwatch clock;

		private double frequency = 1;

		public double Frequency
		{
			get
			{
				return frequency;
			}
			set
			{
				frequency = value;
				raisePropertyChanged("Frequency");
			}
		}			

		public LFO()
		{
			clock = new Stopwatch();
			clock.Start();
		}

		public double getModulation()
		{
			double time = clock.ElapsedMilliseconds / 1000.0;

			double val = Math.Sin(frequency * time * 2 * Math.PI );
			return val;
		}

		public void noteOnTrigger()
		{
			
		}

		public void noteOffTrigger()
		{
			
		}

		public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

		private void raisePropertyChanged(string name)
		{
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs(name));
			}
		}
	}
}
