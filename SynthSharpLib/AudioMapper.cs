using NAudio.Wave;
using SynthSharpLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	public class AudioMapper : WaveProvider32, IDisposable
	{
		private IWavePlayer outputDriver;

		private MultiplexingWaveProvider waveMultiplexer;

		public List<IAudioSource> AudioChain { get; private set; }

		private static int overSamplingFactor = 2;

		public static int InternalSamplingFrequency
		{
			get
			{
				return Synth.SampleFrequency * overSamplingFactor;
			}
		}

		public AudioMapper()
		{
			AudioChain = new List<IAudioSource>();
			waveMultiplexer = new MultiplexingWaveProvider(new List<IWaveProvider>{this}, 2);
			waveMultiplexer.ConnectInputToOutput(0, 1);
		}

		public void initAudio()
		{
			string[] AsioDrivers = NAudio.Wave.AsioOut.GetDriverNames();

			NAudio.Wave.AsioOut asioDriver = new AsioOut(0);
			
			outputDriver = asioDriver;
			//outputDriver.Init(this);
			outputDriver.Init(waveMultiplexer);
			outputDriver.Play();
		}


		public void addToChain(IAudioEffect effect)
		{
			effect.assignAudioSource(AudioChain[AudioChain.Count - 1]);
			AudioChain.Add(effect);
		}


		public void addToChain(IAudioSource source)
		{
			if (AudioChain.Count != 0) throw new InvalidOperationException("An audio source must be the first element in a chain");
			AudioChain.Add(source);
		}


		public override int Read(float[] buffer, int offset, int sampleCount)
		{
			IAudioSource lastInChain = AudioChain[AudioChain.Count - 1];
			double totalVal = 0;

			for (int iBuff = 0; iBuff < sampleCount; iBuff += 1)
			{
				totalVal = 0;
				for (int oS = 0; oS < overSamplingFactor; oS++)
				{
					totalVal += lastInChain.getNextSample();
				}

				buffer[iBuff] = (float)(totalVal / overSamplingFactor);
			}
			return sampleCount * 2;
		}

		public void Dispose()
		{
			outputDriver.Dispose();
		}

		public void noteOn(float key)
		{
			foreach (IAudioSource source in AudioChain)
			{
				ITriggerableSource triggerable = source as ITriggerableSource;
				if (triggerable != null)
				{
					triggerable.NoteOn(key);
				}
			}
		}

		public void noteOff()
		{
			foreach (IAudioSource source in AudioChain)
			{
				ITriggerableSource triggerable = source as ITriggerableSource;
				if (triggerable != null)
				{
					triggerable.NoteOff();
				}
			}
		}

		public void noteChange(float newKey)
		{
			foreach (IAudioSource source in AudioChain)
			{
				ITriggerableSource triggerable = source as ITriggerableSource;
				if (triggerable != null)
				{
					triggerable.ChangeKey(newKey);
				}
			}
		}
	}
}
