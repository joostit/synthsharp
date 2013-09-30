using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SynthSharpGui
{
	public class OctavesConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			double fFactor = System.Convert.ToDouble(value);
			return Math.Log(fFactor) / Math.Log(2.0);
		}

		public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			double shift = System.Convert.ToDouble(value);
			return Math.Pow(2, shift);
		}
	}
}
