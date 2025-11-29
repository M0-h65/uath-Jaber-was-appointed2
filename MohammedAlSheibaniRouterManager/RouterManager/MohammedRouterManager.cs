// RouterManager by Mohammed Al Sheibani
using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace MohammedAlSheibani.Net.RouterManager;

public class MohammedAlSheibaniRouterManager
{
    private readonly Dictionary<(string method, string path), (Type pageType, string methodName)> _routes = new();
    private readonly IServiceProvider _services;

    public MohammedAlSheibaniRouterManager(IServiceProvider services)
    {
        _services = services;
    }

    public void Register(string method, string path, Type pageType, string methodName)
    {
        var key = (method.ToUpperInvariant(), NormalizePath(path));
        _routes[key] = (pageType, methodName);
    }

    private static string NormalizePath(string path)
    {
        if (string.IsNullOrEmpty(path)) return string.Empty;
        return path.TrimEnd('/');
    }

    private static string NormalizePath(PathString path) => path.HasValue ? path.Value!.TrimEnd('/') : string.Empty;

    public async Task<bool> ExecuteAsync(HttpContext context)
    {
        var key = (context.Request.Method.ToUpperInvariant(), NormalizePath(context.Request.Path));
        if (!_routes.TryGetValue(key, out var entry))
        {
            if (key.Item2 == string.Empty && _routes.TryGetValue((key.Item1, "/"), out entry) == false)
            {
                return false;
            }
            else if (key.Item2 == string.Empty)
            {
                // entry was found in fallback
            }
            else
            {
                return false;
            }
        }

        using var scope = _services.CreateScope();
        var page = ActivatorUtilities.CreateInstance(scope.ServiceProvider, entry.pageType);
        var mi = entry.pageType.GetMethod(entry.methodName, BindingFlags.Public | BindingFlags.Instance);
        if (mi == null) return false;

        var result = mi.Invoke(page, null);

        if (result is Task task)
        {
            await task.ConfigureAwait(false);
            var resultProperty = task.GetType().GetProperty("Result");
            if (resultProperty != null)
            {
                var value = resultProperty.GetValue(task);
                if (value != null)
                {
                    context.Response.ContentType = "text/plain; charset=utf-8";
                    await context.Response.WriteAsync(value.ToString()!);
                }
            }
        }
        else if (result != null)
        {
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync(result.ToString()!);
        }

        return true;
    }
}
