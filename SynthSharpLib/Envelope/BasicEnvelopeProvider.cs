using SynthSharp.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib.Envelope
{
	public class BasicEnvelopeProvider : IModulator
	{
		private Boolean noteOn = false;

		Boolean enabled = false;

		private int sustainStartTime = 1;

		private const double minAttackAmplitude = -90;

		private const double maxAttackAmplitude = -1; // 0dB

		private const double endAmplitude = -100; 

		private Stopwatch stopwatch = new Stopwatch();

		private int attackTime = 50;
		public int AttackTime
		{
			get
			{
				return attackTime;
			}
			set
			{
				attackTime = value;
				raisePropertyChanged("Attack");
			}
		}


		private int decayTime = 100;
		public int DecayTime
		{
			get
			{
				return decayTime;
			}
			set
			{
				decayTime = value;
				raisePropertyChanged("Decay");
			}
		}

		private int sustainTime = 100;
		public int SustainTime
		{
			get
			{
				return sustainTime;
			}
			set
			{
				sustainTime = value;
				raisePropertyChanged("SustainTime");
			}
		}


		private double sustainAmplitude = -6;

		/// <summary>
		/// Amplitude at sustainStart in dB
		/// </summary>
		public double SustainAmplitude
		{
			get
			{
				return sustainAmplitude;
			}
			set
			{
				sustainAmplitude = value;
				raisePropertyChanged("SustainAmplitude");
			}
		}


		private int releaseTime = 1000;
		public int ReleaseTime
		{
			get
			{
				return releaseTime;
			}
			set
			{
				releaseTime = value;
				raisePropertyChanged("ReleaseTime");
			}
		}
		

		public BasicEnvelopeProvider()
		{
			updateParameters();
			stopwatch = new Stopwatch();
		}


		public double getModulation()
		{
			if (!enabled) return 0;

			// First determine in which part of the envelope sequence we are
			int elapsed = (int)stopwatch.ElapsedMilliseconds;

			if (noteOn)
			{
				if (elapsed < attackTime) return AmplitudeConverter.ampLogToLin(determineAttack(elapsed));
				if (elapsed < sustainStartTime) return AmplitudeConverter.ampLogToLin(determineDecay(elapsed - attackTime));
				return AmplitudeConverter.ampLogToLin(sustainAmplitude);
			}
			else
			{
				if (elapsed < releaseTime) return AmplitudeConverter.ampLogToLin(determineRelease(elapsed));
			}

			return 0;
		}

		private double determineRelease(int position)
		{
			double retVal = sustainAmplitude + (((endAmplitude -sustainAmplitude) / (double)releaseTime) * position);
			return retVal;
		}

		private double determineAttack(int position)
		{
			double retVal = ((maxAttackAmplitude - minAttackAmplitude) * ((double) position / attackTime)) + minAttackAmplitude;
			return retVal;
		}

		private double determineSustain(int position)
		{
			return sustainAmplitude;
		}

		private double determineDecay(int position)
		{
			double retVal = maxAttackAmplitude + (((sustainAmplitude - maxAttackAmplitude) / (double)decayTime) * position);
			return retVal;
		}

		public void noteOnTrigger()
		{
			enabled = true;
			noteOn = true;
			stopwatch.Restart();
		}

		public void noteOffTrigger()
		{
			noteOn = false;
			stopwatch.Restart();
		}

		private void raisePropertyChanged(string name)
		{
			updateParameters();

			if (PropertyChanged != null)
			{
				PropertyChanged(this, new System.ComponentModel.PropertyChangedEventArgs(name));
			}
		}

		private void updateParameters()
		{
			sustainStartTime = attackTime + decayTime;
		}

		public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
	}
}
