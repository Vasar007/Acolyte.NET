using System;
using System.Threading;
using Acolyte.Assertions;
using Acolyte.Basic.Disposal;

namespace Acolyte.Basic.Laziness
{
    /// <summary>
    /// Creates a value on demand and lets the caller replace or reset it.
    /// </summary>
    /// <remarks>
    /// A lock serializes reads, factory calls and resets in every mode, even when the inner
    /// <see cref="Lazy{T}" /> allows concurrent factories. The optional validator runs outside the lock.
    /// Do not call <see cref="Reset" /> from the factory or disposal action.
    /// </remarks>
    /// <typeparam name="T">The type of value to create.</typeparam>
    public sealed class ResetableLazy<T>
    {
        private readonly object _lock = new object();
        private readonly Func<T> _valueFactory;
        private readonly LazyThreadSafetyMode _mode;
        private readonly Action<T>? _valueChecker;
        private readonly Action<T> _disposeAction;

        private Lazy<T> _lazy;

        /// <summary>
        /// Creates a lazy value with execution and publication synchronization.
        /// </summary>
        /// <param name="valueFactory">The factory for the first read and each read after a reset.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="valueFactory" /> is <see langword="null" />.
        /// </exception>
        public ResetableLazy(
            Func<T> valueFactory)
            : this(valueFactory, isThreadSafe: true)
        {
        }

        /// <summary>
        /// Selects whether the underlying lazy value uses synchronization.
        /// </summary>
        /// <param name="valueFactory">The factory for the first read and each read after a reset.</param>
        /// <param name="isThreadSafe">Use <see langword="true" /> for execution and publication or <see langword="false" /> for no inner synchronization.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="valueFactory" /> is <see langword="null" />.
        /// </exception>
        public ResetableLazy(
            Func<T> valueFactory,
            bool isThreadSafe)
            : this(
                valueFactory,
                isThreadSafe ? LazyThreadSafetyMode.ExecutionAndPublication : LazyThreadSafetyMode.None
            )
        {
        }

        /// <summary>
        /// Applies a thread safety mode to initial creation and each reset.
        /// </summary>
        /// <param name="valueFactory">The factory for the first read and each read after a reset.</param>
        /// <param name="mode">The thread safety mode for each new lazy value.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="valueFactory" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="mode" /> is not a defined thread safety mode.
        /// </exception>
        public ResetableLazy(
            Func<T> valueFactory,
            LazyThreadSafetyMode mode)
            : this(valueFactory, mode, valueChecker: null)
        {
        }

        /// <summary>
        /// Adds optional validation for values that the caller assigns.
        /// </summary>
        /// <param name="valueFactory">The factory for the first read and each read after a reset.</param>
        /// <param name="mode">The thread safety mode for each new lazy value.</param>
        /// <param name="valueChecker">An optional action that validates a replacement before assignment.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="valueFactory" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="mode" /> is not a defined thread safety mode.
        /// </exception>
        public ResetableLazy(
            Func<T> valueFactory,
            LazyThreadSafetyMode mode,
            Action<T>? valueChecker)
            : this(valueFactory, mode, valueChecker, DefaultDisposeAction)
        {
        }

        /// <summary>
        /// Specifies how to validate replacements and release a created value on reset.
        /// </summary>
        /// <param name="valueFactory">The factory for the first read and each read after a reset.</param>
        /// <param name="mode">The thread safety mode for each new lazy value.</param>
        /// <param name="valueChecker">An optional action that validates a replacement before assignment.</param>
        /// <param name="disposeAction">The action to run on the current value during a reset.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="valueFactory" /> is <see langword="null" />. -or-
        /// <paramref name="disposeAction" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="mode" /> is not a defined thread safety mode.
        /// </exception>
        public ResetableLazy(
            Func<T> valueFactory,
            LazyThreadSafetyMode mode,
            Action<T>? valueChecker,
            Action<T> disposeAction)
        {
            _valueFactory = valueFactory.ThrowIfNull();
            _mode = mode.ThrowIfUndefined();
            _valueChecker = valueChecker;
            _disposeAction = disposeAction.ThrowIfNull();
            _lazy = new Lazy<T>(_valueFactory, _mode);
        }

        /// <summary>
        /// Releases the current value if it exists and defers the next factory call until the next read.
        /// </summary>
        /// <remarks>
        /// A reset on another thread waits for the factory to finish. It can dispose the result
        /// while the reader still uses it. The caller must coordinate access to disposable values.
        /// If the disposal action throws, the current value stays in place.
        /// </remarks>
        public void Reset()
        {
            lock (_lock)
            {
                if (_lazy.IsValueCreated)
                {
                    _disposeAction(_lazy.Value);
                }

                _lazy = new Lazy<T>(_valueFactory, _mode);
            }
        }

        /// <summary>
        /// Gets the lazy value or schedules a validated replacement for the next read.
        /// </summary>
        /// <remarks>
        /// <see cref="LazyThreadSafetyMode.PublicationOnly" /> retries a failed factory on the next read.
        /// Other modes cache the exception until reset or replacement. Assignment skips disposal.
        /// After cancellation or a thread interruption, the getter resets and retries once in every mode.
        /// </remarks>
        public T Value
        {
            get
            {
                lock (_lock)
                {
                    return GetProtectedValue();
                }
            }
            set
            {
                _valueChecker?.Invoke(value);

                lock (_lock)
                {
                    _lazy = new Lazy<T>(() => value, _mode);
                }
            }
        }

        private T GetProtectedValue()
        {
            try
            {
                return _lazy.Value;
            }
            catch (ThreadAbortException)
            {
            }
            catch (ThreadInterruptedException)
            {
            }
            catch (OperationCanceledException)
            {
            }

            Reset();
            return _lazy.Value;
        }

        /// <summary>
        /// Gets or sets whether the lazy value exists.
        /// </summary>
        /// <remarks>
        /// Setting this property to <see langword="true" /> forces creation. Setting it to <see langword="false" /> resets a created value.
        /// </remarks>
        public bool IsValueCreated
        {
            get
            {
                lock (_lock)
                    return _lazy.IsValueCreated;
            }
            set
            {
                lock (_lock)
                {
                    if (_lazy.IsValueCreated == value)
                        return;

                    if (value)
                    {
                        if (_lazy.Value is null)
                            return;
                    }
                    else
                    {
                        Reset();
                    }
                }
            }
        }

        private static void DefaultDisposeAction<TIn>(TIn value)
        {
            if (value is IDisposable disposable)
            {
                disposable.DisposeSafe();
            }
        }
    }
}
