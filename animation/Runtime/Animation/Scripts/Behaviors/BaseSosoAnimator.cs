using Soso.UI.Animation.Types;
using Soso.UI.Core.Operations;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Soso.UI.Animation.Behaviors
{
	public abstract class BaseSosoAnimator : UIBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
	{
		/// <summary>
		/// Tracks the animation playing on a single property, so a new one replaces it
		/// </summary>
		protected class Track<T>
		{
			public T FinalValue { get; private set; }

			private CancellationTokenSource _tokenSource;
			private SosoOperation _finalOp;

			public bool IsRunning() => _finalOp != null && _finalOp.Operation.IsFinished() == false;

			/// <summary>
			/// Cancel the current animation and track a new one
			/// </summary>
			/// <param name="finalOp"></param>
			/// <param name="finalValue"></param>
			/// <param name="token"></param>
			public Awaitable Replace(SosoOperation finalOp, T finalValue, CancellationToken token)
			{
				_tokenSource?.Cancel();
				_tokenSource?.Dispose();
				_tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);

				_finalOp = finalOp;
				FinalValue = finalValue;
				return finalOp.GetAwaiter(_tokenSource.Token);
			}
		}

		private CancellationTokenSource _cancellationTokenSource;
		
		
		protected abstract Awaitable RunAnimationsAsync(OPERATION_EVENT e, CancellationToken token);
		
		protected override void OnEnable()
		{
			base.OnEnable();
			_cancellationTokenSource = new CancellationTokenSource();
			RunAnimations(OPERATION_EVENT.OnEnable);
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			_cancellationTokenSource?.Cancel();
			_cancellationTokenSource?.Dispose();
			_cancellationTokenSource = null;
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			RunAnimations(OPERATION_EVENT.OnPointerEnter);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			RunAnimations(OPERATION_EVENT.OnPointerExit);
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			RunAnimations(OPERATION_EVENT.OnPointerDown);
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			RunAnimations(OPERATION_EVENT.OnPointerUp);
		}
		

		private async void RunAnimations(OPERATION_EVENT operationEvent)
		{
			try
			{
				await RunAnimationsAsync(operationEvent, _cancellationTokenSource.Token);
			}
			catch (OperationCanceledException)
			{
				// Do nothing
			}
			catch (Exception e)
			{
				Debug.LogException(e);
			}
		}
	}
}
