using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.Exceptions;

namespace JobRecruitment.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public class ValidationErrorResponse
        {
            public string Field { get; set; } = string.Empty;
            public string ErrorMessage { get; set; } = string.Empty;
        }

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var statusCode = HttpStatusCode.InternalServerError;
            string message = exception.Message;

            switch (exception)
            {
                case NotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    break;

                case BusinessException:
                    statusCode = HttpStatusCode.BadRequest;
                    break;

                case ConflictException:
                    statusCode = HttpStatusCode.Conflict;
                    break;

                case ForbiddenException:
                    statusCode = HttpStatusCode.Forbidden;
                    break;

                case ValidationException valEx:
                {
                    statusCode = HttpStatusCode.UnprocessableEntity;
                    var errors = valEx.Errors.Select(e => new ValidationErrorResponse
                    {
                        Field = e.PropertyName,
                        ErrorMessage = e.ErrorMessage
                    }).ToList();

                    context.Response.StatusCode = (int)statusCode;

                    var valResponse = new
                    {
                        success = false,
                        message = "Validation Error",
                        errors
                    };

                    var valJsonOptions = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };

                    return context.Response.WriteAsync(JsonSerializer.Serialize(valResponse, valJsonOptions));
                }

                default:
                    statusCode = HttpStatusCode.InternalServerError;
                    message = "An unexpected system error occurred. Please try again later.";
                    break;
            }

            context.Response.StatusCode = (int)statusCode;

            var response = new ApiResponse<object>
            {
                Success = false,
                Message = message,
                Data = null
            };

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
        }
    }
}
