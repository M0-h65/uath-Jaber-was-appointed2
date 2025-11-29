// HomePage by Mohammed Al Sheibani
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Pages;

public class HomePage : PageBase
{
    public HomePage(IHttpContextAccessor accessor) : base(accessor) { }

    // No HttpContext parameter — use Context from PageBase
    public Task<string> Index()
    {
        var name = Context.Request.Query["name"].ToString();
        if (string.IsNullOrEmpty(name)) name = "World";
        return Task.FromResult($"Hello {name} from HomePage.Index (no explicit context param) - Mohammed Al Sheibani");
    }

    public Task<string> PostData()
    {
        return Task.FromResult($"Posted to {Context.Request.Path} by Mohammed Al Sheibani");
    }
}
