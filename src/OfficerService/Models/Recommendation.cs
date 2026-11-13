namespace OfficerService.Models;

public class Recommendation
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public int FarmerId { get; set; }
    public int OfficerId { get; set; }
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
