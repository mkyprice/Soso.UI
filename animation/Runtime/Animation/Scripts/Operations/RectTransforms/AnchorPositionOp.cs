using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation.Operations.RectTransforms
{
    public class AnchorPositionOp : RectTransformTimeOp
    {
        private readonly Vector2 _target;
        private Vector2 _start;

        public AnchorPositionOp(RectTransform transform, Vector2 target, float durationSec, EASING easing) : base(transform, durationSec, easing)
        {
            _target = target;
            _start = transform.anchoredPosition;
        }

        public override void Start()
        {
            if (IsTargetAlive())
            {
                _start = Transform.anchoredPosition;
            }
        }
        
        protected override void Apply(float value)
        {
            Transform.anchoredPosition = Vector2.LerpUnclamped(_start, _target, value);
        }

        public override void Finish()
        {
            base.Finish();

            if (IsTargetAlive())
            {
                Transform.anchoredPosition = _target;
            }
        }
    }
}