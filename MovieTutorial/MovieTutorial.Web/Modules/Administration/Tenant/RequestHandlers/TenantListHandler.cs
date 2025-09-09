using Serenity.Services;
using MyRequest = Serenity.Services.ListRequest;
using MyResponse = Serenity.Services.ListResponse<MovieTutorial.Administration.TenantRow>;
using MyRow = MovieTutorial.Administration.TenantRow;

namespace MovieTutorial.Administration;

public interface ITenantListHandler : IListHandler<MyRow, MyRequest, MyResponse> { }

public class TenantListHandler : ListRequestHandler<MyRow, MyRequest, MyResponse>, ITenantListHandler
{
    public TenantListHandler(IRequestContext context)
            : base(context)
    {
    }
}