using DiffApi.Domain.Entities;

namespace DiffApi.Application.Interfaces;

public interface IDiffRepository
{
    Diff GetOrCreate(string id);
    Diff? Get(string id);
}