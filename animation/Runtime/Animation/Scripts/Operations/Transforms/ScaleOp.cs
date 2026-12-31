using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation.Operations.Transforms
{
    public class ScaleOp : TweenOp<Transform, Vector3>
    {
        public ScaleOp(Transform transform, Vector2 target, float durationSec, EASING easing) 
            : base(transform, new Vector3(target.x, target.y, transform.localScale.z), durationSec, easing)
        {
        }

        protected override Vector3 Read()
        {
            return Target.localScale;
        }
        protected override void Write(Vector3 value)
        {
            Target.localScale = value;
        }
        protected override Vector3 Lerp(Vector3 from, Vector3 to, float t)
        {
            return Vector3.LerpUnclamped(from, to, t);
        }
    }
}