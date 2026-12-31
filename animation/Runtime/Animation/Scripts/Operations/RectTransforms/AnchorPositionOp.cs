using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation.Operations.RectTransforms
{
    public class AnchorPositionOp : TweenOp<RectTransform, Vector2>
    {
        public AnchorPositionOp(RectTransform transform, Vector2 target, float durationSec, EASING easing) 
            : base(transform, target, durationSec, easing)
        {
        }

        protected override Vector2 Read()
        {
            return Target.anchoredPosition;
        }
        protected override void Write(Vector2 value)
        {
            Target.anchoredPosition = value;
        }
        protected override Vector2 Lerp(Vector2 from, Vector2 to, float t)
        {
            return Vector2.LerpUnclamped(from, to, t);
        }
    }
}