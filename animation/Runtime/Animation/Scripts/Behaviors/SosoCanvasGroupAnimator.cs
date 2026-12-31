using Soso.UI.Animation.Behaviors.Helpers;
using Soso.UI.Animation.Types;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Soso.UI.Animation.Behaviors
{
	[RequireComponent(typeof(CanvasGroup))]
	public class SosoCanvasGroupAnimator : BaseSosoAnimator
	{
		public List<SosoCanvasGroupAnimation> Animations;
		
		private readonly AnimatorTrack<float> _fade = new AnimatorTrack<float>();
		private CanvasGroup _canvasGroup;
        
		protected override void Awake()
		{
			base.Awake();
            
			_canvasGroup = GetComponent<CanvasGroup>();
		}

		protected override void OnDisable()
		{
			if (_fade.IsRunning())
			{
				_canvasGroup.alpha = _fade.FinalValue;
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

		private Awaitable Play(SosoCanvasGroupAnimation anim, CancellationToken token)
		{
			if (anim.HasStartingValue)
			{
				_canvasGroup.alpha = anim.StartingValue;
			}

			var op = _canvasGroup.AnimateFade(anim.Value, anim.Duration, anim.Anim);
			return _fade.Replace(op, anim.Value, token);
		}
	}
}
