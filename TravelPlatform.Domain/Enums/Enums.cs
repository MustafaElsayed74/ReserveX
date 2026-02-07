namespace TravelPlatform.Domain.Enums;

public enum UserStatus
{
    Unverified = 0,
    Active = 1,
    Deactivated = 2,
    Deleted = 3
}

public enum UserRole
{
    User = 0,
    Admin = 1,
    Support = 2
}

public enum OtpPurpose
{
    EmailVerification = 0,
    PasswordReset = 1,
    EmailChange = 2,
    AccountLinking = 3
}

public enum BookingCategory
{
    Tour = 0,
    Flight = 1,
    Car = 2,
    Hotel = 3
}

public enum BookingStatus
{
    Pending = 0,
    Confirmed = 1,
    Cancelled = 2,
    Completed = 3,
    Refunded = 4
}

public enum PaymentStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2,
    Refunded = 3,
    PartialRefund = 4
}

public enum ReviewStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public enum AuditAction
{
    Create = 0,
    Update = 1,
    Delete = 2,
    StatusChange = 3,
    Login = 4,
    LinkProvider = 5,
    UnlinkProvider = 6
}

public enum TourDifficulty
{
    Easy = 0,
    Moderate = 1,
    Hard = 2,
    Expert = 3
}
