using NAudio.Wave;
using SynthSharpLib.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib
{
	public class AudioMapper : WaveProvider32, IDisposable
	{
		private FileStream outFileStream;

		private IWavePlayer outputDriver;

		private MultiplexingWaveProvider waveMultiplexer;

		public List<IAudioSource> AudioChain { get; private set; }

		private static int overSamplingFactor = 2;

		bool writeToFile = true;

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
			if (writeToFile)
			{
				outFileStream = new FileStream("AudioOut.raw", FileMode.Create);
			}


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
			double[] realSampleData = new double[sampleCount * overSamplingFactor];
			int realSampleIndex = 0;
			double realSample;
			IAudioSource lastInChain = AudioChain[AudioChain.Count - 1];
			double totalVal = 0;
			double meanVal = 0;
			for (int iBuff = 0; iBuff < sampleCount; iBuff += 1)
			{
				totalVal = 0;
				for (int oS = 0; oS < overSamplingFactor; oS++)
				{
					realSample =  lastInChain.getNextSample();
					realSampleData[realSampleIndex] = realSample;
					totalVal += realSample;
					realSampleIndex++;
				}
				meanVal = totalVal / overSamplingFactor;
				buffer[iBuff] = (float) meanVal;
			}

			if (writeToFile)
			{
				addFloatSamplesToFile(realSampleData);
			}

			return sampleCount * 2;
		}


		private void addFloatSamplesToFile(double[] samples)
		{
			byte[] data = new byte[samples.Length * 2];
			short tmp;
			byte[] byteTmp;
			for (int i = 0; i < samples.Length; i++)
			{
				tmp = fromFixedPoint(samples[i]);
				byteTmp = BitConverter.GetBytes(tmp);
				data[i * 2] = byteTmp[0];
				data[(i * 2) + 1] = byteTmp[1];
			}
			outFileStream.Write(data, 0, data.Length);
		}

		/// <summary>
		/// Converts the provided fixed point value ( -1 to 1) to a short value
		/// </summary>
		/// <param name="val">a double value from -1 to 1</param>
		/// <returns>a signed short</returns>
		public static short fromFixedPoint(double val)
		{
			int retVal = 0;

			retVal = (int)Math.Round(val * 32768.0);

			if (retVal > 32767) retVal = 32767;
			if (retVal < -32768) retVal = -32768;

			return (short)retVal;
		}


		public void Dispose()
		{
			outputDriver.Dispose();
			if (writeToFile)
			{
				outFileStream.Close();
				outFileStream.Dispose();
			}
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
