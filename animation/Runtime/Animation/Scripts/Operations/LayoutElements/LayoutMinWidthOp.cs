using Soso.UI.Core.Types;
using UnityEngine;
using UnityEngine.UI;

namespace Soso.UI.Animation.Operations.LayoutElements
{
	public class LayoutMinWidthOp : TweenOp<LayoutElement, float>
	{
		public LayoutMinWidthOp(LayoutElement layout, float target, float durationSec, EASING easing) 
			: base(layout, target, durationSec, easing)
		{
		}

		protected override float Read()
		{
			return Target.minWidth;
		}
		protected override void Write(float value)
		{
			Target.minWidth = value;
		}
		protected override float Lerp(float from, float to, float t)
		{
			return Mathf.Lerp(from, to, t);
		}
	}
}
