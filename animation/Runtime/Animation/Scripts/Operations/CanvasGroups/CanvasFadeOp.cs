using Soso.UI.Core.Operations;
using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation.Operations.CanvasGroups
{
	public class CanvasFadeOp : TimeOperation
	{
		private readonly CanvasGroup _canvasGroup;
		private readonly float _end;
		private float _start;
		
		public CanvasFadeOp(CanvasGroup group, float target, float durationSec, EASING easing) : base(durationSec, easing)
		{
			_canvasGroup = group;
			_end = target;
		}

		public override void Start()
		{
			if (IsTargetAlive())
			{
				_start = _canvasGroup.alpha;
			}
		}

		public override void Finish()
		{
			base.Finish();
			
			_canvasGroup.alpha = _end;
		}
		
		protected override bool IsTargetAlive()
		{
			return _canvasGroup;
		}
		protected override void Apply(float value)
		{
			_canvasGroup.alpha = Mathf.Lerp(_start, _end, value);
		}
	}
}
