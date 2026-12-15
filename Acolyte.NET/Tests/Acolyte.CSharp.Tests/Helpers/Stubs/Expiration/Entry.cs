using System;
using Acolyte.Common;
using Acolyte.Tests.Collections.Concurrent;

namespace Acolyte.Tests.Helpers.Stubs.Expiration
{
    internal sealed class Entry : IHaveCreationTime
    {
        private Action? _onRead;

        public int Id { get; }
        public DateTime Created { get; set; }

        public DateTime CreationTimeUtc
        {
            get
            {
                var onRead = _onRead;
                _onRead = null;
                onRead?.Invoke();
                return Created;
            }
        }

        public Entry(DateTime created, int id)
        {
            Created = created;
            Id = id;
        }

        public void OnExpirationCheck(ExpirationCheck phase, Action action)
        {
            _onRead = phase switch
            {
                ExpirationCheck.CleanupScan => action,
                ExpirationCheck.BeforeRemoval => () => _onRead = action,
                _ => throw new ArgumentOutOfRangeException(nameof(phase)),
            };
        }

        public override bool Equals(object? obj)
        {
            return obj is Entry other && other.Id == Id;
        }

        public override int GetHashCode()
        {
            return Id;
        }
    }
}
