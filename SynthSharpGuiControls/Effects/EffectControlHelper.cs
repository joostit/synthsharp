using SynthSharpLib;
using SynthSharpLib.Effects;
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
			if (effect as EnvelopeEffect != null) return new EnvelopeFilterGui((EnvelopeEffect)effect);
            if (effect as ChorusEffect != null) return new ChorusEffectGui((ChorusEffect)effect);

			Label label = new Label();
			label.Content = "No controls";
			UserControl ctrl = new UserControl();
			ctrl.Content = label;
			return ctrl;
		}
	}
}
