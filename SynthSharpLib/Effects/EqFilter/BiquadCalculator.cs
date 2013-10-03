using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SynthSharpLib.Effects.EqFilter
{
	public static class BiquadCalculator
	{

		private const double SQRT2 = 1.4142135623730951;

		public static BiquadCoefficients getCoefficients(double Fs, EqualizerSettings eqSets)
		{
			BiquadCoefficients coeffs = new BiquadCoefficients();

			double a0;
			double a1;
			double a2;
			double b1;
			double b2;
			double norm;

			double V = Math.Pow(10, Math.Abs(eqSets.Gain) / 20);
			double K = Math.Tan(Math.PI * eqSets.F / Fs);

			switch (eqSets.Type)
			{
				case FilterTypes.LowPass:
					norm = 1 / (1 + K / eqSets.Q + K * K);
					a0 = K * K * norm;
					a1 = 2 * a0;
					a2 = a0;
					b1 = 2 * (K * K - 1) * norm;
					b2 = (1 - K / eqSets.Q + K * K) * norm;
					break;

				case FilterTypes.HighPass:
					norm = 1 / (1 + K / eqSets.Q + K * K);
					a0 = 1 * norm;
					a1 = -2 * a0;
					a2 = a0;
					b1 = 2 * (K * K - 1) * norm;
					b2 = (1 - K / eqSets.Q + K * K) * norm;
					break;

				case FilterTypes.BandPass:
					norm = 1 / (1 + K / eqSets.Q + K * K);
					a0 = K / eqSets.Q * norm;
					a1 = 0;
					a2 = -a0;
					b1 = 2 * (K * K - 1) * norm;
					b2 = (1 - K / eqSets.Q + K * K) * norm;
					break;

				case FilterTypes.Notch:
					norm = 1 / (1 + K / eqSets.Q + K * K);
					a0 = (1 + K * K) * norm;
					a1 = 2 * (K * K - 1) * norm;
					a2 = a0;
					b1 = a1;
					b2 = (1 - K / eqSets.Q + K * K) * norm;
					break;

				case FilterTypes.Peak:
					if (eqSets.Gain >= 0)
					{    // boost
						norm = 1 / (1 + 1 / eqSets.Q * K + K * K);
						a0 = (1 + V / eqSets.Q * K + K * K) * norm;
						a1 = 2 * (K * K - 1) * norm;
						a2 = (1 - V / eqSets.Q * K + K * K) * norm;
						b1 = a1;
						b2 = (1 - 1 / eqSets.Q * K + K * K) * norm;
					}
					else
					{    // cut
						norm = 1 / (1 + V / eqSets.Q * K + K * K);
						a0 = (1 + 1 / eqSets.Q * K + K * K) * norm;
						a1 = 2 * (K * K - 1) * norm;
						a2 = (1 - 1 / eqSets.Q * K + K * K) * norm;
						b1 = a1;
						b2 = (1 - V / eqSets.Q * K + K * K) * norm;
					}
					break;
				case FilterTypes.LowShelf:
					if (eqSets.Gain >= 0)
					{    // boost
						norm = 1 / (1 + SQRT2 * K + K * K);
						a0 = (1 + Math.Sqrt(2 * V) * K + V * K * K) * norm;
						a1 = 2 * (V * K * K - 1) * norm;
						a2 = (1 - Math.Sqrt(2 * V) * K + V * K * K) * norm;
						b1 = 2 * (K * K - 1) * norm;
						b2 = (1 - SQRT2 * K + K * K) * norm;
					}
					else
					{    // cut
						norm = 1 / (1 + Math.Sqrt(2 * V) * K + V * K * K);
						a0 = (1 + SQRT2 * K + K * K) * norm;
						a1 = 2 * (K * K - 1) * norm;
						a2 = (1 - SQRT2 * K + K * K) * norm;
						b1 = 2 * (V * K * K - 1) * norm;
						b2 = (1 - Math.Sqrt(2 * V) * K + V * K * K) * norm;
					}
					break;
				case FilterTypes.HighShelf:
					if (eqSets.Gain >= 0)
					{    // boost
						norm = 1 / (1 + SQRT2 * K + K * K);
						a0 = (V + Math.Sqrt(2 * V) * K + K * K) * norm;
						a1 = 2 * (K * K - V) * norm;
						a2 = (V - Math.Sqrt(2 * V) * K + K * K) * norm;
						b1 = 2 * (K * K - 1) * norm;
						b2 = (1 - SQRT2 * K + K * K) * norm;
					}
					else
					{    // cut
						norm = 1 / (V + Math.Sqrt(2 * V) * K + K * K);
						a0 = (1 + SQRT2 * K + K * K) * norm;
						a1 = 2 * (K * K - 1) * norm;
						a2 = (1 - SQRT2 * K + K * K) * norm;
						b1 = 2 * (K * K - V) * norm;
						b2 = (V - Math.Sqrt(2 * V) * K + K * K) * norm;
					}
					break;
				default:
					throw new InvalidOperationException("Unknown filter type: " + eqSets.Type);
			}

			coeffs.a0 = (float)a0;
			coeffs.a1 = (float)a1;
			coeffs.a2 = (float)a2;
			coeffs.b1 = (float)b1;
			coeffs.b2 = (float)b2;

			return coeffs;
		}

	}
}
