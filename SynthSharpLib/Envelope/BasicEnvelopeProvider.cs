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

		private int sustainStartTime = 1;
		private int releaseStartTime = 2;
		private int envelopeEndTime = 3;

		private const double minAttackAmplitude = -90;

		private const double maxAttackAmplitude = 0; // 0dB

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
			// First determine in which part of the envelope sequence we are
			int elapsed = (int)stopwatch.ElapsedMilliseconds;

			if (elapsed < attackTime) return AmplitudeConverter.ampLogToLin(determineAttack(elapsed));
			if (elapsed < sustainStartTime) return AmplitudeConverter.ampLogToLin(determineDecay(elapsed - attackTime));
			if (elapsed < releaseStartTime) return AmplitudeConverter.ampLogToLin(determineSustain(elapsed - sustainStartTime));
			if (elapsed < envelopeEndTime) return AmplitudeConverter.ampLogToLin(determineRelease(elapsed - releaseStartTime));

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

		public void trigger()
		{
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
			releaseStartTime = sustainStartTime + SustainTime;
			envelopeEndTime = releaseStartTime + releaseTime;
		}

		public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
	}
}
