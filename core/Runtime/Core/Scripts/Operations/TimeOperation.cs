using Soso.UI.Core.Helpers;
using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Core.Operations
{
    public abstract class TimeOperation : SosoOperation
    {
        protected float EasedValue => GetValue();
        
        private float _dt = 0f;
        private readonly float _durationSec;
        private readonly float _invDurationSec;
        private bool _unscaled = true;
        private readonly EASING _easing;

        protected TimeOperation(float durationSec, EASING easing)
        {
            _durationSec = durationSec;
            if (_durationSec != 0)
            {
                _invDurationSec = 1f / _durationSec;
            }
            _easing = easing;
        }

        /// <summary>
        /// Uses delta time
        /// </summary>
        /// <returns></returns>
        public TimeOperation Scaled()
        {
            _unscaled = false;
            return this;
        }

        public override void Update()
        {
            if (IsTargetAlive() == false)
            {
                SetCanceled();
                return;
            }
            
            float delta;
            if (_unscaled) delta = Mathf.Min(Time.unscaledDeltaTime, Time.maximumDeltaTime);
            else delta = Time.deltaTime;

            if (_durationSec > 0)
            {
                _dt = Mathf.Clamp01(_dt + delta * _invDurationSec);
            }
            else
            {
                _dt = 1;
            }

            Apply(EasedValue);

            if (_dt >= 1f)
            {
                SetFinished();
            }
        }

        protected abstract bool IsTargetAlive();
        protected abstract void Apply(float value);

        private float GetValue()
        {
            return SosoEasing.Ease(_dt, _easing);
        }
    }
}