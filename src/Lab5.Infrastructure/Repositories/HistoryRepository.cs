using Lab5.Application.Abstractions.Repositories;
using Lab5.Domain.Operations;

namespace Lab5.Infrastructure.Repositories;

public class HistoryRepository : IHistoryRepository
{
    private readonly Dictionary<Guid, List<IOperation>> _operations = [];

    public void Add(Guid accountId, IOperation operation)
    {
        if (_operations.ContainsKey(accountId))
        {
            _operations[accountId].Add(operation);
        }
        else
        {
            _operations.Add(accountId, []);
        }
    }

    public ICollection<IOperation> TryGetHistoryById(Guid accountId)
    {
        return _operations.ContainsKey(accountId) ? [] : _operations[accountId];
    }
}