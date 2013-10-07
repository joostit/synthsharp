using SynthSharpLib;
using SynthSharpLib.Effects.Distortion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace SynthSharpGuiControls.Effects
{
	public static class EffectControlHelper
	{

		public static UserControl getUserControlForEffect(IAudioEffect effect)
		{
			if (effect as DistortionEffect != null) return new DistortionGui((DistortionEffect)effect);
			if (effect as SynthSharpLib.Effects.EqFilter.EqFilter != null) return new EqEffectGui((SynthSharpLib.Effects.EqFilter.EqFilter)effect);

			throw new KeyNotFoundException("No User control for the specified effect");
		}

	}
}
