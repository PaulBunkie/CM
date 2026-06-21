namespace CryptoMonitor.db
{
    public enum AlertStatus
    {
        Inactive = 0, 
        Active = 1,
        Deleted = 2
    }

    public enum AlertDirection
    {
        Long = 0,
        Short = 1
    }

    public enum AlertType
    {
        Trigger = 0,
        Limit = 1
    }
}