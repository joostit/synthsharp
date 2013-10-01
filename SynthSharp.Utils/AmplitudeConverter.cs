using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SynthSharp.Utils
{
	public class AmplitudeConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			double inVal = System.Convert.ToDouble(value);
			double outVal = ampLinToLog(inVal);
			return outVal;
		}

		public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			double inVal = System.Convert.ToDouble(value);
			double outVal = ampLogToLin(inVal);
			return outVal;
		}


		/// <summary>
		/// Converts a linear amplitude value to a logarithmic amplitude value
		/// </summary>
		/// <param name="linearAmplitude">The linear amplitude value</param>
		/// <returns>The logarithmic amplitude value </returns>
		public static double ampLinToLog(double linearAmplitude)
		{
			return (20.0 * Math.Log(linearAmplitude)) / (Math.Log(10.0));
		}

		/// <summary>
		/// Converts a logarithmic amplitude value to a linear amplitude value
		/// </summary>
		/// <param name="linearAmplitude">The logarithmic amplitude value</param>
		/// <returns>The linear amplitude value </returns>
		public static double ampLogToLin(double logAmplitude)
		{
			return Math.Pow(10.0, (logAmplitude / 20.0));
		}
	}
}
