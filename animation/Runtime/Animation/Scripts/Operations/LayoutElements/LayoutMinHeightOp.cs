using Soso.UI.Core.Types;
using UnityEngine;
using UnityEngine.UI;

namespace Soso.UI.Animation.Operations.LayoutElements
{
	public class LayoutMinHeightOp : TweenOp<LayoutElement, float>
	{
		public LayoutMinHeightOp(float durationSec, EASING easing, LayoutElement layout, float target) 
			: base(layout, target, durationSec, easing)
		{
		}

		protected override float Read()
		{
			return Target.minHeight;
		}
		protected override void Write(float value)
		{
			Target.minHeight = value;
		}
		protected override float Lerp(float from, float to, float t)
		{
			return Mathf.Lerp(from, to, t);
		}
	}
}
