using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation.Operations.Transforms
{
    public class LocalRotationOp : TransformTimeOp
    {
        private readonly Quaternion _target;
        private Quaternion _start;

        public LocalRotationOp(Transform transform, Vector3 target, float durationSec, EASING easing) : base(transform, durationSec, easing)
        {
            _target = Quaternion.Euler(target.x, target.y, target.z);
        }

        public override void Start()
        {
            if (IsTargetAlive())
            {
                _start = Transform.localRotation;
            }
        }
        
        protected override void Apply(float value)
        {
            Transform.localRotation = Quaternion.LerpUnclamped(_start, _target, value);
        }

        public override void Finish()
        {
            base.Finish();
            
            Transform.localRotation = _target;
        }
    }
}