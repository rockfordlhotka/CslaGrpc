using Grpc.Core;
using Grpc.Core.Interceptors;

namespace CslaGrpc.Server;

public class ExceptionLoggingInterceptor : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(request, context);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SERVER EXCEPTION] {ex.GetType().Name}: {ex.Message}");
            var inner = ex.InnerException;
            while (inner != null)
            {
                Console.WriteLine($"  [INNER] {inner.GetType().Name}: {inner.Message}");
                Console.WriteLine($"  {inner.StackTrace?.Split('\n').FirstOrDefault()?.Trim()}");
                inner = inner.InnerException;
            }
            throw;
        }
    }
}
