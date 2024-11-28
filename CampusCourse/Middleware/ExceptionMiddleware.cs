using CampusCourse.Domain.Models;
using CampusCourse.Middleware.Exception;

namespace CampusCourse.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (BadRequestException e)
            {
                _logger.LogError(e.Message);
                await HandleExceptionAsync(context, StatusCodes.Status400BadRequest, e.Message);
            }
            catch (UnauthorizedException e)
            {
                _logger.LogError(e.Message);
                await HandleExceptionAsync(context, StatusCodes.Status401Unauthorized, e.Message);
            }
            catch (ForbiddenException e)
            {
                _logger.LogError(e.Message);
                await HandleExceptionAsync(context, StatusCodes.Status403Forbidden, e.Message);
            }
            catch (NotFoundException e)
            {
                _logger.LogError(e.Message);
                await HandleExceptionAsync(context, StatusCodes.Status404NotFound, e.Message);
            }
            catch (ConflictException e)
            {
                _logger.LogError(e.Message);
                await HandleExceptionAsync(context, StatusCodes.Status409Conflict, e.Message);
            }
            catch (UnsupportedMediaTypeException e)
            {
                _logger.LogError(e.Message);
                await HandleExceptionAsync(context, StatusCodes.Status415UnsupportedMediaType, e.Message);
            }
            catch (System.Exception e)
            {
                _logger.LogError(e.Message);
                await HandleExceptionAsync(context, StatusCodes.Status500InternalServerError, e.Message);
            }
        }


        private static Task HandleExceptionAsync(HttpContext context, int statusCode, string message)
        {
            context.Response.StatusCode = statusCode;
            return context.Response.WriteAsJsonAsync(new Response
            {
                Code = statusCode.ToString(),
                Message = message
            });
        }
    }
}
