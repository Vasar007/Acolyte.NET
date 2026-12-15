using Acolyte.Threading;

namespace Acolyte.Functions
{
    /// <summary>
    /// Assigns consecutive keys in the order that callers increment the counter.
    /// </summary>
    /// <typeparam name="TElement">The input type of the key selector.</typeparam>
    public sealed class IncrementalKeyGenerator<TElement>
    {
        private readonly CounterInt64 _counter;


        /// <summary>
        /// Starts the key sequence at zero.
        /// </summary>
        public IncrementalKeyGenerator()
        {
            _counter = new CounterInt64();
        }

        /// <summary>
        /// Starts the key sequence at a specified value.
        /// </summary>
        /// <param name="startValue">The first key to return.</param>
        public IncrementalKeyGenerator(
            long startValue)
        {
            _counter = new CounterInt64(startValue);
        }

        // Keep parameter to allow use this function directly in LINQ methods.
        /// <summary>
        /// Reserves the next key atomically.
        /// </summary>
        /// <param name="_">The element to index. Its value does not affect the key.</param>
        /// <returns>The counter value before the increment.</returns>
        public long GetKey(TElement _)
        {
            return _counter.ExchangeIncrement();
        }

        /// <summary>
        /// Restarts the sequence at zero.
        /// </summary>
        /// <returns>The counter value after the reset.</returns>
        public long Reset()
        {
            return _counter.Reset();
        }
    }
}
