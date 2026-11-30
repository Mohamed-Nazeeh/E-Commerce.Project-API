using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce._ِApplication.Common
{
    public sealed record Error(
    string code,
    string description,
    ErrorType Type = ErrorType.Failure)
    {
        public static Error Failure(
            string code = "General.Failure",
            string description = "A General Failure Has Occurred")
            => new Error(code, description, ErrorType.Failure);

        public static Error Validation(
            string code = "General.Validation",
            string description = "A Validation Error Has Occurred")
            => new Error(code, description, ErrorType.Validation);

        public static Error NotFound(
            string code = "General.NotFound",
            string description = "A Not Found Error Has Occurred")
            => new Error(code, description, ErrorType.NotFound);

        public static Error Conflict(
            string code = "General.Conflict",
            string description = "A Conflict Error Has Occurred")
            => new Error(code, description, ErrorType.Conflict);

        public static Error Unauthorized(
            string code = "General.Unauthorized",
            string description = "An Unauthorized Error Has Occurred")
            => new Error(code, description, ErrorType.Unauthorized);

        public static Error Forbidden(
            string code = "General.Forbidden",
            string description = "A Forbidden Error Has Occurred")
            => new Error(code, description, ErrorType.Forbidden);

        public static Error InvalidCredentials(
            string code = "General.InvalidCredentials",
            string description = "Invalid Credentials")
            => new Error(code, description, ErrorType.InvalidCredentials);
    }
}
