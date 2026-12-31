using Soso.UI.Core.Operations;
using System.Threading;
using UnityEngine;

namespace Soso.UI.Animation.Behaviors.Helpers
{
	/// <summary>
	/// Tracks the animation playing on a single property, so a new one replaces it
	/// </summary>
	public class AnimatorTrack<T>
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
}
