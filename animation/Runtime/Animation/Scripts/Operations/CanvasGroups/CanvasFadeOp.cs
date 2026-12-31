using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation.Operations.CanvasGroups
{
	public class CanvasFadeOp : TweenOp<CanvasGroup, float>
	{
		public CanvasFadeOp(CanvasGroup group, float target, float durationSec, EASING easing) 
			: base(group, target, durationSec, easing)
		{
		}

		protected override float Read()
		{
			return Target.alpha;
		}
		protected override void Write(float value)
		{
			Target.alpha = value;
		}
		protected override float Lerp(float from, float to, float t)
		{
			return Mathf.Lerp(from, to, t);
		}
	}
}
