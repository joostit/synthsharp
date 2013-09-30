using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	public class OscillatorSettings : INotifyPropertyChanged
	{

		private float frequencyFactor = 1;

		public float FrequencyFactor
		{
			get
			{
				return frequencyFactor;
			}
			set
			{
				frequencyFactor = value;
				raisePropertyChanged("FrequencyFactor");
			}
		}


		private int pitchShiftNotes = 0;

		public int PitchShiftNotes
		{
			get
			{
				return pitchShiftNotes;
			}
			set
			{
				pitchShiftNotes = value;
				raisePropertyChanged("PitchShiftNotes");
			}
		}


		private int pitchShiftCents = 0;

		public int PitchShiftCents
		{
			get
			{
				return pitchShiftCents;
			}
			set
			{
				pitchShiftCents = value;
				raisePropertyChanged("PitchShiftCents");
			}
		}


		private float amplitude = 0.00001f;

		public float Amplitude
		{
			get
			{
				return amplitude;
			}
			set
			{
				amplitude = value;
				raisePropertyChanged("Amplitude");
			}

		}


		private Waveforms waveform = Waveforms.Sine;

		public Waveforms Waveform
		{
			get
			{
				return waveform;
			}
			set
			{
				waveform = value;
				raisePropertyChanged("Waveform");
			}
		}


		public event PropertyChangedEventHandler PropertyChanged;


		private void raisePropertyChanged(string propId)
		{
			if (PropertyChanged != null)
			{
				PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propId));
			}
		}

		public OscillatorSettings()
		{
			Amplitude = 0.00001f;
			FrequencyFactor = 1;
			PitchShiftCents = 0;
			PitchShiftNotes = 0;
			Waveform = Waveforms.Sine;
		}
	}
}
