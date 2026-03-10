using Management.Models;
using System.ComponentModel.DataAnnotations;

public class DocumentEditVm
{
    public int Id { get; set; }

    [Required]
    public int TrackingNumber { get; set; } = 0;

    [Required]
    public string Department { get; set; }

    [Required]
    public DocumentTypeSchema DocumentType { get; set; }

    [Required]
    public string Employee { get; set; }

    [Required]
    public ApprovalSchema Approval { get; set; }

    public string? DocumentDetails { get; set; }
    public string? ReceivedBy { get; set; }
    public string? Status { get; set; }
    public string? Remarks { get; set; }
}