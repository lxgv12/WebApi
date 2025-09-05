namespace WebApi.BackEnd.Common.Base;

[ApiController]
[Route("api/[controller]/[action]")]
public abstract class BaseApiController(ISender sender) : ControllerBase
{
    protected readonly ISender _sender = sender;
}
