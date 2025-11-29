// PageBase by Mohammed Al Sheibani
using Microsoft.AspNetCore.Http;

namespace Pages;

public abstract class PageBase
{
    private readonly IHttpContextAccessor _accessor;
    protected HttpContext Context => _accessor.HttpContext!;
    public PageBase(IHttpContextAccessor accessor) => _accessor = accessor;
}
