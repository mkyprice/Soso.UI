using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation.Operations.Transforms
{
    public class LocalRotationOp : TweenOp<Transform, Quaternion>
    {
        public LocalRotationOp(Transform transform, Vector3 target, float durationSec, EASING easing) 
            : base(transform, Quaternion.Euler(target.x, target.y, target.z), durationSec, easing)
        {
        }

        protected override Quaternion Read()
        {
            return Target.localRotation;
        }
        protected override void Write(Quaternion value)
        {
            Target.localRotation = value;
        }
        protected override Quaternion Lerp(Quaternion from, Quaternion to, float t)
        {
            return Quaternion.LerpUnclamped(from, to, t);
        }
    }
}