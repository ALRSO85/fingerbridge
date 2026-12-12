using System.Threading;

namespace FingerBridge
{
    internal sealed class BiometricOperationGate
    {
        private readonly object _sync = new object();
        private bool _isRunning;
        private bool _cancelRequested;

        public bool TryEnter()
        {
            lock (_sync)
            {
                if (_isRunning)
                    return false;

                _isRunning = true;
                _cancelRequested = false;
                return true;
            }
        }

        public void RequestCancellation()
        {
            lock (_sync)
            {
                if (_isRunning)
                    _cancelRequested = true;
            }
        }

        public bool IsCancellationRequested(CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return true;

            lock (_sync)
            {
                return _cancelRequested;
            }
        }

        public void Exit()
        {
            lock (_sync)
            {
                _isRunning = false;
                _cancelRequested = false;
            }
        }
    }
}
