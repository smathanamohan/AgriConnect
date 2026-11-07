namespace AgriConnect.Shared.Enums;

public enum UserRole { Farmer, Supplier, Officer, Admin }

public enum RequestStatus
{
    Pending, Quoted, UnderReview, Approved, Rejected, Confirmed, Delivered, Cancelled
}

public enum QuotationStatus { Submitted, Approved, Rejected, Accepted }

public enum VerificationStatus { Pending, Approved, Rejected }
