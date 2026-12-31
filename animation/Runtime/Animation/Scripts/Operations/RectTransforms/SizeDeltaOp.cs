using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation.Operations.RectTransforms
{
	public class SizeDeltaOp : RectTransformTimeOp
	{
		private readonly Vector2 _target;
		private Vector2 _start;
		
		public SizeDeltaOp(float durationSec, EASING easing, RectTransform transform, Vector2 target) : base(transform, durationSec, easing)
		{
			_target = target;
		}

		public override void Start()
		{
			if (IsTargetAlive())
			{
				_start = Transform.sizeDelta;
			}
		}
		
		protected override void Apply(float value)
		{
			Transform.sizeDelta = Vector2.LerpUnclamped(_start, _target, value);
		}

		public override void Finish()
		{
			base.Finish();

			Transform.sizeDelta = _target;
		}
	}
}
