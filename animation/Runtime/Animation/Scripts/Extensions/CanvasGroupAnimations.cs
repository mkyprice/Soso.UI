using Soso.UI.Animation.Operations.CanvasGroups;
using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation
{
	public static class CanvasGroupAnimations
	{
		public static CanvasFadeOp AnimateFade(this CanvasGroup cg, float target, float duration, EASING easing)
		{
			return new CanvasFadeOp(cg, target, duration, easing);
		}
	}
}
