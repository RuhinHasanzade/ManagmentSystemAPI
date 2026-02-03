using ManagmentSystem.Business.Abstractions;
using ManagmentSystem.Business.Dtos.ResultDtos;

namespace ManagmentSystem.Presentation.Middlewares;

public class GlobalExceptionHandler
{
    private readonly RequestDelegate _next;

    public GlobalExceptionHandler(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex) {
            {
                ResultDto errorResult = new()
                {
                    IsSucced = false,
                    Message = "Internal server Error",
                    StatusCode = 500
                };

                if (ex is IBaseException baseException )
                {
                    errorResult.Message = ex.Message;
                    errorResult.StatusCode = baseException.StatusCode;
                }

                await context.Response.WriteAsJsonAsync(errorResult);
            }

        }
    }


}