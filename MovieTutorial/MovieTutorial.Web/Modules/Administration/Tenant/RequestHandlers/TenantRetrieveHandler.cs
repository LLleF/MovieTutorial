using Serenity.Services;
using MyRequest = Serenity.Services.RetrieveRequest;
using MyResponse = Serenity.Services.RetrieveResponse<MovieTutorial.Administration.TenantRow>;
using MyRow = MovieTutorial.Administration.TenantRow;

namespace MovieTutorial.Administration;

public interface ITenantRetrieveHandler : IRetrieveHandler<MyRow, MyRequest, MyResponse> { }

public class TenantRetrieveHandler : RetrieveRequestHandler<MyRow, MyRequest, MyResponse>, ITenantRetrieveHandler
{
    public TenantRetrieveHandler(IRequestContext context)
            : base(context)
    {
    }
}