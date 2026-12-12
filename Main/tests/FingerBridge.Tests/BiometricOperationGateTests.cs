using System.Threading;
using System.Threading.Tasks;
using FingerBridge;
using Xunit;

namespace FingerBridge.Tests
{
    public sealed class BiometricOperationGateTests
    {
        [Fact]
        public async Task Only_one_concurrent_operation_can_enter()
        {
            const int callerCount = 32;
            var gate = new BiometricOperationGate();
            var ready = new CountdownEvent(callerCount);
            var start = new ManualResetEventSlim(false);
            var activeOperations = 0;
            var maximumActiveOperations = 0;
            var acceptedOperations = 0;
            var tasks = new Task[callerCount];

            for (var index = 0; index < callerCount; index++)
            {
                tasks[index] = Task.Factory.StartNew(() =>
                {
                    ready.Signal();
                    start.Wait();
                    if (!gate.TryEnter())
                        return;

                    Interlocked.Increment(ref acceptedOperations);
                    var active = Interlocked.Increment(ref activeOperations);
                    UpdateMaximum(ref maximumActiveOperations, active);
                    Thread.SpinWait(10000);
                    Interlocked.Decrement(ref activeOperations);
                    gate.Exit();
                }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            }

            ready.Wait();
            start.Set();
            await Task.WhenAll(tasks);

            Assert.Equal(1, maximumActiveOperations);
            Assert.InRange(acceptedOperations, 1, callerCount);
        }

        [Fact]
        public void Cancellation_is_cleared_when_the_next_operation_enters()
        {
            var gate = new BiometricOperationGate();

            Assert.True(gate.TryEnter());
            gate.RequestCancellation();
            Assert.True(gate.IsCancellationRequested(CancellationToken.None));

            gate.Exit();

            Assert.True(gate.TryEnter());
            Assert.False(gate.IsCancellationRequested(CancellationToken.None));
            gate.Exit();
        }

        [Fact]
        public void Cancellation_token_is_observed_by_the_gate()
        {
            var gate = new BiometricOperationGate();
            using (var cancellation = new CancellationTokenSource())
            {
                Assert.True(gate.TryEnter());
                cancellation.Cancel();

                Assert.True(gate.IsCancellationRequested(cancellation.Token));
                gate.Exit();
            }
        }

        private static void UpdateMaximum(ref int maximum, int value)
        {
            int current;
            do
            {
                current = maximum;
                if (value <= current)
                    return;
            }
            while (Interlocked.CompareExchange(ref maximum, value, current) != current);
        }
    }
}
