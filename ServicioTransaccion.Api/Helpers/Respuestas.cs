using Microsoft.AspNetCore.Mvc;

namespace ServicioTransaccion.Api.Helpers
{
    public class Respuestas
    {
        public static IActionResult Success(object? data = null)
        {
            return new OkObjectResult(new
            {
                ok = true,
                data = data
            });
        }

        public static IActionResult Created(object? data, string? message = null)
        {
            return new ObjectResult(new
            {
                ok = true,
                message = message,
                data = data
            })
            {
                StatusCode = StatusCodes.Status201Created
            };
        }

        public static IActionResult Error(string message, int statusCode = 400)
        {
            return new ObjectResult(new
            {
                ok = false,
                message = message
            })
            {
                StatusCode = statusCode
            };
        }
    }
}
