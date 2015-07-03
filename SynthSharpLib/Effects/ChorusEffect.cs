using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib.Effects
{
	public class ChorusEffect : IAudioEffect
	{

		int inPtr = 0;
		int outPtr = 0;

		LFO lfo = new LFO();

		private int bufferSize;

		double[] buffer = new double[4096];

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

        int bufferSweepRange = 128;

		public int BufferSize
		{
			get
			{
				return bufferSize;
			}
			set
			{
				bufferSize = value;
				outPtr = bufferSize;
				raisePropertyChanged("BufferSize");
			}
		}
		
		private IAudioSource source;


		public string Name
		{
			get { return "Chorus"; }
		}


		public ChorusEffect()
		{
			BufferSize = 400;
			lfo.Frequency = 1;
		}

		public void assignAudioSource(IAudioSource source)
		{
			this.source = source;
		}

        public double getNextSample()
        {
            double sample = source.getNextSample();
            if (enabled)
            {
                putInBuffer(sample);

                double lfoVal = lfo.getModulation();
                double bufferValue = getFromBuffer(lfoVal);
                return bufferValue; //(.6 * sample) * (.4 * bufferValue);
            }
            else
            {
                return sample;
            }
        }

		private void putInBuffer(double val)
		{
			buffer[inPtr] = val;
			inPtr++;
			if (inPtr >= bufferSize)
			{
				inPtr = 0;
			}
		}

		private double lastVal = 0;
		private double lastSweep = 0;
		private double getFromBuffer(double sweepPosition)
		{
			double retVal = 0;
			double shift = bufferSweepRange * sweepPosition;

			double totalindex = outPtr + shift;

			int intIndex = (int) Math.Round(totalindex);
			double distanceFromIndex = intIndex - totalindex;

			int sideIndex = intIndex;

			if (distanceFromIndex > 0) sideIndex = intIndex + 1;
			if (distanceFromIndex < 0) sideIndex = intIndex - 1;

			double absDistancefromIndex = Math.Abs(distanceFromIndex);

			intIndex = fitIndexInBuffer(intIndex);
			sideIndex = fitIndexInBuffer(sideIndex);

			double baseVal = buffer[intIndex];
			double sideVal = buffer[sideIndex];

			double correction = (sideVal - baseVal) * absDistancefromIndex;

			retVal = baseVal;// +correction;

			//Debug stuff
			if (Math.Abs(retVal - lastVal) > 0.5)
			{

			}
			lastVal = retVal;
			lastSweep = sweepPosition;

			outPtr++;
			if (outPtr >= bufferSize)
			{
				outPtr = 0;
			}

			return retVal;
		}


		public int fitIndexInBuffer(int raw)
		{
			int retval = raw;
			if (raw >= bufferSize)
			{
				retval = raw % bufferSize;
			}

			if (raw < 0)
			{
				retval = (bufferSize + (raw % bufferSize));
			}

			return retval;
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
