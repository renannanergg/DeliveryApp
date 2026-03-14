using DeliveryApp.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace DeliveryApp.Api.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problemDetails = new ProblemDetails
        {
            Instance = httpContext.Request.Path
        };

        // Se for erro de validação do FluentValidation (nosso Behavior)
        if (exception is ValidationException validationException)
        {
            problemDetails.Title = "Erro de Validação";
            problemDetails.Status = (int)HttpStatusCode.BadRequest;
            problemDetails.Detail = "Um ou mais erros de validação ocorreram.";
            problemDetails.Extensions["errors"] = validationException.Errors
                .Select(e => new { e.PropertyName, e.ErrorMessage });
        }
        else if (exception is DomainException domainException)
        {
            problemDetails.Title = "Erro de Negócio";
            problemDetails.Status = (int)HttpStatusCode.UnprocessableEntity; // 422 é o padrão para regras de negócio violadas
            problemDetails.Detail = domainException.Message;
        }
        else
        {
            // Erro genérico (Banco fora, erro de código, etc)
            problemDetails.Title = "Erro Interno do Servidor";
            problemDetails.Status = (int)HttpStatusCode.InternalServerError;
            problemDetails.Detail = exception.Message; 
        }

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true; // Indica que o erro foi tratado
    }
}