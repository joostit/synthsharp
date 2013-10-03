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
					throw new InvalidOperationException("Unkwon filter type");
			}

			coeffs.a0 = (float)a0;
			coeffs.a1 = (float)a1;
			coeffs.a2 = (float)a2;
			coeffs.b1 = (float)b1;
			coeffs.b2 = (float)b2;

			return coeffs;
		}


		public static BiquadCoefficients getCoefficients2(double Fs, EqualizerSettings eqSets)
		{
			BiquadCoefficients coeffs = new BiquadCoefficients();

			double a0 = 1;
			double a1 = 0;
			double a2 = 0;
			double b0 = 1;
			double b1 = 0;
			double b2 = 0;

			double A;
			if (eqSets.Type == FilterTypes.Peak || eqSets.Type == FilterTypes.Shelf)
			{
				A = Math.Pow(10, (eqSets.Gain / 40));
			}
			else
			{
				A = Math.Pow(10, (eqSets.Gain / 20));
			}

			double w0 = 2.0 * Math.PI * eqSets.F / Fs;

			double alpha = 0;
			switch (eqSets.Type)
			{
				case FilterTypes.Peak:
					alpha = Math.Sin(w0) / (2 * eqSets.Q);		// For Q-factos filters
					break;
				default:
					throw new Exception("Unknown filter type");
			}


			if (eqSets.Type == FilterTypes.Peak)
			{
				b0 = 1.0 + alpha * A;
				b1 = -2.0 * Math.Cos(w0);
				b2 = 1.0 - alpha * A;

				a0 = 1 + (alpha / A);
				a1 = -2 * Math.Cos(w0);
				a2 = 1 - alpha / A;
			}


			// Normalize with a0
			b0 = b0 / a0;
			b1 = b1 / a0;
			b2 = b2 / a1;

			a1 = a1 / a0;
			a2 = a2 / a0;

			//// Normalize so that all coefficients are <= 0
			//double n0r = Math.Abs(b0);
			//double n1r = Math.Abs(b1);
			//double n2r = Math.Abs(b2);


			double total = Math.Abs(b0 + b1 + b2);
			double factor = 1 / (total);


			//double factor = getMax(n0r, n1r, n2r);
			b0 = b0 * factor;
			b1 = b1 * factor;
			b2 = b2 * factor;

			a1 = a1 * factor;
			a2 = a2 * factor;

			

			// Store in coeffiencts data object;
			coeffs.a0 = (float)b0;
			coeffs.a1 = (float)b0;
			coeffs.a2 = (float)b1;

			coeffs.b1 = (float)a1;
			coeffs.b2 = (float)a2;

			return coeffs;
		}


		private static double getMax(double n0, double n1, double n2)
		{
			if (n0 > 1)
			{
				if (n0 >= n1) return n0;
				if (n0 >= n2) return n0;
			}

			if (n1 > 1)
			{
				if (n1 >= n0) return n1;
				if (n1 >= n2) return n1;
			}

			if (n2 > 1)
			{
				if (n2 >= n0) return n2;
				if (n2 >= n1) return n2;
			}

			return 1;
		}

	}
}
