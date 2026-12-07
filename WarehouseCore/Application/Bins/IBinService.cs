using Application.Bins.Requests;
using Application.Bins.Responses;
using Infrastructure.ResponsePatterns;
namespace Application.Bins;
public interface IBinService
{
    Task<Result<IReadOnlyList<BinResponse>>> AddSectionAsync(AddSectionRequest request, CancellationToken token);
    Task<Result<IReadOnlyList<BinResponse>>> AddLevelsAsync(AddLevelRequest request, CancellationToken token);
    Task<Result<IReadOnlyList<BinResponse>>> AddRowAsync(AddRowRequest request, CancellationToken token);
}