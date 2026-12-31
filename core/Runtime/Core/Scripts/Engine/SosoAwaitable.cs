using Soso.UI.Core.Operations;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Soso.UI.Core.Engine
{
    sealed public partial class SosoAwaitable
    {
        public bool IsReady
        {
            get => _parent == null || _parent.IsFinished();
        }
        public Action OnFinished;
        private readonly ISosoOperation _operation;
        private bool _isFinished;
        private bool _isCanceled;
        private bool _isStarted;
        private AwaitableCompletionSource _awaiter;
        private SosoAwaitable _parent;
        private readonly List<SosoAwaitable> _children = new List<SosoAwaitable>();
        private readonly List<CancellationTokenRegistration> _myRegistrations = new List<CancellationTokenRegistration>();

        public SosoAwaitable(ISosoOperation operation)
        {
            _operation = operation;
            _isStarted = false;
            SosoUIEngine.Register(this);
        }

        public void Update()
        {
            if (IsFinished())
            {
                return;
            }
            
            if (_isStarted == false)
            {
                _isStarted = true;
                _operation.Start();
            }
            
            _operation.Update();
        }

        public SosoAwaitable Then(SosoAwaitable next)
        {
            next._parent = this;
            _children.Add(next);
            return next;
        }

        public void SetFinished()
        {
            if (IsFinished()) return;

            _isFinished = true;
            ReleaseTokens();
            
            _operation.Finish();
            
            SosoUIEngine.Deregister(this);

            _awaiter?.TrySetResult();

            try
            {
                OnFinished?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        public void SetException(Exception exception)
        {
            _isFinished = true;
            ReleaseTokens();

            foreach (var child in _children)
            {
                child.SetCanceled();
            }
            
            if (_awaiter == null || _awaiter.TrySetException(exception) == false)
            {
                Debug.LogException(exception);
            }
        }

        public void SetCanceled()
        {
            if (IsFinished() == false)
            {
                _isFinished = true;
                _isCanceled = true;
                ReleaseTokens();
            }

            // Always try to cancel children
            foreach (var child in _children)
            {
                child.SetCanceled();
            }
            _awaiter?.TrySetCanceled();
        }

        public bool IsFinished()
        {
            return _isFinished || _isCanceled;
        }

        public Awaitable GetAwaiter(CancellationToken token = default)
        {
            if (_awaiter != null)
            {
                return _awaiter.Awaitable;
            }
            return SetAwaiter(new AwaitableCompletionSource(), token);
        }

        private Awaitable SetAwaiter(AwaitableCompletionSource awaiter, CancellationToken token)
        {
            if (awaiter == null)
            {
                return null;
            }
            LinkToken(token);
            _awaiter = awaiter;
            
            // Are we already finished?
            if (IsFinished())
            {
                if (_isCanceled) _awaiter.TrySetCanceled();
                else _awaiter.TrySetResult();
            }
            return _awaiter.Awaitable;
        }
        
        private void LinkToken(CancellationToken token)
        {
            if (IsFinished() || token.CanBeCanceled == false) return;

            _myRegistrations.Add(token.Register(SetCanceled));
            
            // Pass the token up the chain so getting the final awaiter and cancelling will cancel all
            _parent?.LinkToken(token);
        }

        private void ReleaseTokens()
        {
            foreach (var tokenReg in _myRegistrations)
            {
                tokenReg.Dispose();
            }
            _myRegistrations.Clear();
        }
    }
}