using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Behaviors
{
    public static class AuditLogActions
    {
        // Authetnication
        public const string UserLoggedin = "User Logged in";
        public const string UserLoggedOut = "User Logged out";
        public const string TokenRefreshed = "New Access Token Issued";
        public const string EmailVerificationSent = "Email Verification Token Sent";
        public const string EmailVerified = "Email Verified";

        // User
        public const string UserRegistered = "New User Registered";
        public const string UserUpdated = "User Information Updated";
        public const string UserDeleted = "User Deleted";
        public const string UserPasswordUpdated = "User Password Updated";

        // Session
        public const string SessionCreated = "Session Created";
        public const string SessionEnded = "Session Ended";
        public const string SessionRevoked = "Session Revoked";
        public const string SessionRemoved = "Session Removed";
        public const string SessionPending = "Session Pending";

        //Addresss
        public const string NewAddressCreated = "Address Created";
        public const string DefaultAddressChanged = "Default Address Changed";
        public const string AddressUpdated = "Address Updated";
        public const string AddressDeleted = "Address Deleted";

        //Phone Number
        public const string NewPhoneNumberCreated = "New Phone Number Created";
        public const string DefaultPhoneNumberChanged = "Default Phone Number Changed";
        public const string PhoneNumberUpdated = "Phone Number Updated";
        public const string PhoneNumberDeleted = "Phone Number Deleted";

    }
}
