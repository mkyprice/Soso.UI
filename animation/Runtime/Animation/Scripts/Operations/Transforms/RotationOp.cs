using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation.Operations.Transforms
{
    public class RotationOp : TweenOp<Transform, Quaternion>
    {
        public RotationOp(Transform transform, Vector3 target, float durationSec, EASING easing) 
            : base(transform, Quaternion.Euler(target.x, target.y, target.z), durationSec, easing)
        {
        }

        protected override Quaternion Read()
        {
            return Target.rotation;
        }
        protected override void Write(Quaternion value)
        {
            Target.rotation = value;
        }
        protected override Quaternion Lerp(Quaternion from, Quaternion to, float t)
        {
            return Quaternion.LerpUnclamped(from, to, t);
        }
    }
}