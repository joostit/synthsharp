using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SynthSharp.Utils
{
	public class LogSliderConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			double fVal = System.Convert.ToDouble(value);
			return Math.Log10(fVal);
		}

		public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			double sliderVal = System.Convert.ToDouble(value);
			return Math.Pow(10, sliderVal);
		}
	}
}
