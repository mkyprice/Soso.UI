using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation.Operations.RectTransforms
{
	public class SizeDeltaOp : TweenOp<RectTransform, Vector2>
	{
		public SizeDeltaOp(float durationSec, EASING easing, RectTransform transform, Vector2 target) 
			: base(transform, target, durationSec, easing)
		{
		}

		protected override Vector2 Read()
		{
			return Target.sizeDelta;
		}
		protected override void Write(Vector2 value)
		{
			Target.sizeDelta = value;
		}
		protected override Vector2 Lerp(Vector2 from, Vector2 to, float t)
		{
			return Vector2.LerpUnclamped(from, to, t);
		}
	}
}
