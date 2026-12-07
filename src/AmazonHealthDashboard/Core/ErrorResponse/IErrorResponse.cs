using System.Threading;
using System.Threading.Tasks;
using AmazonHealthDashboard.Core.Models;

namespace AmazonHealthDashboard.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
