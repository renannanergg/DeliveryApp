using System.Threading.Tasks;
using System.Threading;

namespace DeliveryApp.Domain.Interfaces;

public interface IUnitOfWork
{
    Task<int> CommitAsync(CancellationToken cancellationToken = default);
}
