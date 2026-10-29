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

        // Color
        public const string NewColorCreated = "New Color Created";
        public const string ColorDeleted = "Color Deleted";
        public const string ColorActiveStatusToggled = "Color Active Status Toggled";
        public const string ColorUpdated = "Color Updated";

        // Color
        public const string DesignCreated = "Design Created";
        public const string DesignDeleted = "Design Deleted";
        public const string DesignActiveStatusToggled = "Design Active Status Toggled";
        public const string DesignUpdated = "Design Updated";

        // Color
        public const string CategoryCreated = "Category Created";
        public const string CategoryDeleted = "Category Deleted";
        public const string CategoryActiveStatusToggled = "Category Active Status Toggled";
        public const string CategoryUpdated = "Category Updated";

        // Product
        public const string ProductCreated = "Product Created";
        public const string ProductDeleted = "Product Deleted";
        public const string ProductActiveStatusToggled = "Product Active Status Toggled";
        public const string ProductUpdated = "Product Updated";
        public const string ProductFeaturedStatusToggled = "Product Featured Status Toggled";
        public const string ProductActioveStatusToggled = "Product Active Status Toggled";
        public const string ProductStatusChanged = "Product Status Changed";
        public const string ProductGenderChanged = "Product Gender Changed";
        public const string ProductAgeGroupChanged = "Product Age Group Changed";
        public const string DesignLinked = "New Design Linked";
        public const string DesignUnlinked = "Linked Design Removed";

        // Product Variant
        public const string ProductVariantCreated = "Product Variant Created";
        public const string ProductVariantActiveStatusToggled = "Product variant Active Status Toggled";
        public const string ProductVariantDeleted = "Product Variant Deleted";

        // Product Image
        public const string ProductImageCreated = "Product Image Created";
        public const string ProductImageDeleted = "Product Image Deleted";

        // Inventory
        public const string InventoryIncreased = "Inventory Increased";
        public const string InventoryDecreased = "Inventory Decreased";
        public const string LowStockThresholdUpdated = "Low Stock Threshold Updated";

        // Collection
        public const string CollectionCreated = "Collection Created";
        public const string CollectionDeleted = "Collection Deleted";
        public const string CollectionUpdated = "Collection Updated";
        public const string ProductDeletedFromCollection = "Product Deleted from Collection";
        public const string ProductAddedToCollection = "Product Added to Collection";


        // Supabase Storage
        public const string UploadUrlIssued = "Upload Url Issued";

    }
}
