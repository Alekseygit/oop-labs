using Lab5.Domain.Operations;

namespace Lab5.Application.Abstractions.Repositories;

public interface IHistoryRepository
{
    void Add(Guid accountId, IOperation operation);

    ICollection<IOperation> TryGetHistoryById(Guid accountId);
}