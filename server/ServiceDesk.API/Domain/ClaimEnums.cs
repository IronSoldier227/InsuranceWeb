namespace ServiceDesk.API.Domain;

public enum ClaimStatus
{
    New,           
    UnderReview,   
    Approved,      
    Rejected,      
    Issued      
}

public enum ClaimPriority
{
    Low,    
    Medium, 
    High    
}