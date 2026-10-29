using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Behaviors
{
    public static class ErrorCodes
    {
        // Authentication & Authorization
        public const string InvalidCredentials = "INVALID_CREDENTIALS";
        public const string DuplicateEmail = "DUPLICATE_EMAIL";
        public const string EmailNotVerified = "EMAIL_NOT_VERIFIED";
        public const string AccountDeactivated = "ACCOUNT_DEACTIVATED";
        public const string UserNotFound = "USER_NOT_FOUND";
        public const string InvalidRefreshToken = "INVALID_REFRESH_TOKEN";
        public const string TokenExpired = "TOKEN_EXPIRED";
        public const string TokenInvalid = "TOKEN_INVALID";
        public const string InsufficientPermissions = "INSUFFICIENT_PERMISSIONS";
        public const string Unauthorized = "UNAUTHORIZED";
        public const string DefaultRoleNotSet = "DEFAULT_ROLE_NOT_SET";
        public const string InvalidToken = "INVALID_TOKEN";
        public const string RegistrationFailed = "REGISTRATION_FAILED";
        public const string FailedToGenerateRefreshToken = "FAILED_TO_GENERATE_REFRESH_TOKEN";
        public const string TokenAlreadyVerified = "TOKEN_ALREADY_VERIFIED";

        // Validation (Input errors)
        public const string ValidationFailed = "VALIDATION_FAILED";
        public const string InvalidFormat = "INVALID_FORMAT";
        public const string MissingRequiredField = "MISSING_REQUIRED_FIELD";
        public const string InvalidLength = "INVALID_LENGTH";
        public const string InvalidEmailFormat = "INVALID_EMAIL_FORMAT";
        public const string InvalidPassword = "INVALID_PASSWORD";
        public const string PasswordTooWeak = "PASSWORD_TOO_WEAK";

        // Resource Not Found (404)
        public const string ResourceNotFound = "RESOURCE_NOT_FOUND";
        public const string SessionNotFound = "SESSION_NOT_FOUND";

        // Business Logic & Conflict (409, 422, 400)
        public const string Conflict = "CONFLICT";
        public const string DuplicateKey = "DUPLICATE_KEY";
        public const string InvalidOperation = "INVALID_OPERATION";
        public const string DuplicateName = "DUPLICATE_NAME";
        public const string DuplicateSlug = "DUPLICATE_SLUG";

        // Internal / System
        public const string InternalError = "INTERNAL_SERVER_ERROR";
        public const string DatabaseError = "DATABASE_ERROR";
        public const string ServiceUnavailable = "SERVICE_UNAVAILABLE";
        public const string ConfigurationError = "CONFIGURATION_ERROR";
        public const string DependencyFailure = "DEPENDENCY_FAILURE";
        public const string OperationFailed = "OPERATION_FAILED";

        // Generic – when nothing else fits
        public const string BadRequest = "BAD_REQUEST";
        public const string Forbidden = "FORBIDDEN";
        public const string NotFound = "NOT_FOUND";
    }
}
