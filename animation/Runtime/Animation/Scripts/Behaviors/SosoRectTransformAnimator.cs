using Soso.UI.Animation.Behaviors.Helpers;
using System.Collections.Generic;
using System.Threading;
using Soso.UI.Animation.Types;
using Soso.UI.Core.Operations;
using System;
using UnityEngine;

namespace Soso.UI.Animation.Behaviors
{
    public class SosoRectTransformAnimator : BaseSosoAnimator
    {
        [SerializeField] public List<SosoRectTransformAnimation> Animations;
        
        private readonly Dictionary<RECT_OPERATION_TYPE, AnimatorTrack<Vector3>> _tracks = new Dictionary<RECT_OPERATION_TYPE, AnimatorTrack<Vector3>>();
        private RectTransform _transform;
        
        protected override void Awake()
        {
            base.Awake();
            
            _transform = GetComponent<RectTransform>();
        }

        protected override void OnDisable()
        {
            foreach (var pair in _tracks)
            {
                if (pair.Value.IsRunning())
                {
                    SetValue(pair.Key, pair.Value.FinalValue);
                }
            }
            base.OnDisable();
        }

        protected override async Awaitable RunAnimationsAsync(OPERATION_EVENT e, CancellationToken token)
        {
            var awaitables = new List<Awaitable>();
            foreach (var anim in Animations)
            {
                if (anim.Event == e)
                {
                    awaitables.Add(Play(anim, token));
                }
            }
            foreach (var awaitable in awaitables)
            {
                await awaitable;
            }
        }

        private Awaitable Play(SosoRectTransformAnimation anim, CancellationToken token)
        {
            if (_tracks.TryGetValue(anim.OpType, out var track) == false)
            {
                track = new AnimatorTrack<Vector3>();
                _tracks[anim.OpType] = track;
            }

            Vector3 start;
            if (anim.HasStartingValue)
            {
                start = anim.StartingValue;
            }
            else if (track.IsRunning())
            {
                start = track.FinalValue;
            }
            else
            {
                start = GetValue(anim.OpType);
            }

            if (anim.HasStartingValue) SetValue(anim.OpType, start);

            var op = Animate(anim, anim.Value);
            if (anim.ReturnToStart)
            {
                op = op.Then(Animate(anim, start));
            }

            return track.Replace(op, anim.ReturnToStart ? start : anim.Value, token);
        }
        
        private Vector3 GetValue(RECT_OPERATION_TYPE type)
        {
            switch (type)
            {
                case RECT_OPERATION_TYPE.AnchorPosition: return _transform.anchoredPosition;
                case RECT_OPERATION_TYPE.Scale: return _transform.localScale;
                case RECT_OPERATION_TYPE.Rotate: return _transform.localEulerAngles;
                case RECT_OPERATION_TYPE.SizeDelta: return _transform.sizeDelta;
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        private void SetValue(RECT_OPERATION_TYPE type, Vector3 value)
        {
            switch (type)
            {
                case RECT_OPERATION_TYPE.AnchorPosition:
                    _transform.anchoredPosition = value;
                    break;
                case RECT_OPERATION_TYPE.Scale:
                    value.z = _transform.localScale.z;
                    _transform.localScale = value;
                    break;
                case RECT_OPERATION_TYPE.Rotate:
                    _transform.localRotation = Quaternion.Euler(value);
                    break;
                case RECT_OPERATION_TYPE.SizeDelta:
                    _transform.sizeDelta = value;
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        private SosoOperation Animate(SosoRectTransformAnimation anim, Vector3 target)
        {
            switch (anim.OpType)
            {
                case RECT_OPERATION_TYPE.AnchorPosition:
                    return _transform.AnimateAnchorPosition(target, anim.Duration, anim.Anim);
                case RECT_OPERATION_TYPE.Scale:
                    return _transform.AnimateLocalScale(target, anim.Duration, anim.Anim);
                case RECT_OPERATION_TYPE.Rotate:
                    return _transform.AnimateLocalRotation(target, anim.Duration, anim.Anim);
                case RECT_OPERATION_TYPE.SizeDelta:
                    return _transform.AnimateSizeDelta(target, anim.Duration, anim.Anim);
                default: throw new ArgumentOutOfRangeException(nameof(anim), anim.OpType, null);
            }
        }
    }
}