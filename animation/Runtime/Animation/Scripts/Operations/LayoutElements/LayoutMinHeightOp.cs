using Soso.UI.Core.Types;
using UnityEngine;
using UnityEngine.UI;

namespace Soso.UI.Animation.Operations.LayoutElements
{
	public class LayoutMinHeightOp : LayoutElementOp
	{
		private readonly float _target;
		private float _start;
		
		public LayoutMinHeightOp(float durationSec, EASING easing, LayoutElement layout, float target) : base(durationSec, easing, layout)
		{
			_target = target;
		}

		public override void Start()
		{
			if (IsTargetAlive())
			{
				_start = Layout.minHeight;
			}
		}
		
		protected override void Apply(float value)
		{
			Layout.minHeight = Mathf.Lerp(_start, _target, value);
		}
	}
}
