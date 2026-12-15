using System.Collections;
using System.Collections.Generic;
using Acolyte.Assertions;
using Acolyte.Basic.Disposal;

namespace Acolyte.Ranges
{
    public sealed class RangeEnumerator<T> : Disposable, IEnumerator<T?>, IEnumerator
    {
        // TODO: optimize this enumerator for small ranges (store all values in cache).
        // TODO: accept configuration instead of raw parameters.

        private readonly IEnumerable<T> _originalRange;

        private IEnumerator<T> _originalEnumerator;

        public bool IsInfinite { get; }

        public T? Current { get; private set; }

        object? IEnumerator.Current => Current;


        public RangeEnumerator(
            IEnumerable<T> originalRange,
            bool isInfinite)
        {
            _originalRange = originalRange.ThrowIfNull(nameof(originalRange));
            IsInfinite = isInfinite;

            _originalEnumerator = _originalRange.GetEnumerator();
            Current = default;
        }

        public bool MoveNext()
        {
            if (!_originalEnumerator.MoveNext())
            {
                if (!IsInfinite) return false;

                _originalEnumerator.Dispose();
                _originalEnumerator = _originalRange.GetEnumerator();
                if (!_originalEnumerator.MoveNext()) return false;
            }

            Current = _originalEnumerator.Current;

            return true;
        }

        public void Reset()
        {
            _originalEnumerator.Reset();
        }

        #region IDisposable Implementation

        protected override void DisposeInternal()
        {
            _originalEnumerator.Dispose();
        }

        #endregion
    }


    public static class RangeEnumerator
    {
        public static RangeEnumerator<T> Create<T>(
            IEnumerable<T> originalRange,
            bool isInfinite)
        {
            return new RangeEnumerator<T>(
                originalRange: originalRange,
                isInfinite: isInfinite
            );
        }
    }
}
