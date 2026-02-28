using DiffApi.Application.Interfaces;
using DiffApi.Domain.Entities;
using System.Collections.Concurrent;

namespace DiffApi.Infrastructure.Repositories
{
    public class InMemoryDiffRepository : IDiffRepository
    {
        private readonly ConcurrentDictionary<string, Diff> _store = new();
        public Diff GetOrCreate(string id)
        {
            return _store.GetOrAdd(id, new Diff(id));
        }

        public Diff? Get(string id)
        {
            _store.TryGetValue(id, out var diff);
            return diff;
        }
    }
}
