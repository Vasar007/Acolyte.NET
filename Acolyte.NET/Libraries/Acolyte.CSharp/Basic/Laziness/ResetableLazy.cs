using System;
using System.Threading;
using Acolyte.Assertions;
using Acolyte.Basic.Disposal;

namespace Acolyte.Basic.Laziness
{
    public sealed class ResetableLazy<T>
    {
        private readonly object _lock = new object();
        private readonly Func<T> _valueFactory;
        private readonly LazyThreadSafetyMode _mode;
        private readonly Action<T>? _valueChecker;
        private readonly Action<T> _disposeAction;

        private Lazy<T> _lazy;

        public ResetableLazy(
            Func<T> valueFactory)
            : this(valueFactory, isThreadSafe: true)
        {
        }

        public ResetableLazy(
            Func<T> valueFactory,
            bool isThreadSafe)
            : this(
                valueFactory,
                isThreadSafe ? LazyThreadSafetyMode.ExecutionAndPublication : LazyThreadSafetyMode.None
            )
        {
        }

        public ResetableLazy(
            Func<T> valueFactory,
            LazyThreadSafetyMode mode)
            : this(valueFactory, mode, valueChecker: null)
        {
        }

        public ResetableLazy(
            Func<T> valueFactory,
            LazyThreadSafetyMode mode,
            Action<T>? valueChecker)
            : this(valueFactory, mode, valueChecker, DefaultDisposeAction)
        {
        }

        public ResetableLazy(
            Func<T> valueFactory,
            LazyThreadSafetyMode mode,
            Action<T>? valueChecker,
            Action<T> disposeAction)
        {
            _valueFactory = valueFactory.ThrowIfNull(nameof(valueFactory));
            _mode = mode.ThrowIfUndefined(nameof(mode));
            _valueChecker = valueChecker;
            _disposeAction = disposeAction.ThrowIfNull(nameof(disposeAction));
            _lazy = new Lazy<T>(_valueFactory, _mode);
        }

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
