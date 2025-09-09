using Serenity.Services;
using MyRequest = Serenity.Services.SaveRequest<MovieTutorial.Administration.TenantRow>;
using MyResponse = Serenity.Services.SaveResponse;
using MyRow = MovieTutorial.Administration.TenantRow;

namespace MovieTutorial.Administration;

public interface ITenantSaveHandler : ISaveHandler<MyRow, MyRequest, MyResponse> { }

public class TenantSaveHandler : SaveRequestHandler<MyRow, MyRequest, MyResponse>, ITenantSaveHandler
{
    public TenantSaveHandler(IRequestContext context)
            : base(context)
    {
    }
}