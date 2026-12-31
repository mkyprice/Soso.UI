using Soso.UI.Core.Operations;
using Soso.UI.Core.Types;

namespace Soso.UI.Animation.Operations
{
	public abstract class TweenOp<TTarget, TValue> : TimeOperation 
		where TTarget : UnityEngine.Object
	{
		protected readonly TTarget Target;
		private readonly TValue _end;
		private TValue _start;

		protected TweenOp(TTarget target, TValue end, float durationSec, EASING easing) : base(durationSec, easing)
		{
			Target = target;
			_end = end;
		}

		protected abstract TValue Read();
		protected abstract void Write(TValue value);
		protected abstract TValue Lerp(TValue from, TValue to, float t);

		protected override bool IsTargetAlive()
		{
			return Target;
		}
		
		public override void Start()
		{
			if (IsTargetAlive())
			{
				_start = Read();
			}
		}
		
		protected override void Apply(float value)
		{
			Write(Lerp(_start, _end, value));
		}
		
		public override void Finish()
		{
			Write(_end);
		}
	}
}
