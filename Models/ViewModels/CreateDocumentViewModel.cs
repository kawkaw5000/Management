using System.ComponentModel.DataAnnotations;
namespace Management.Models.ViewModels

{

    public class CreateDocumentViewModel
    {
        [Required]
        public string Department { get; set; }
        [Required]
        public DocumentTypeSchema DocumentType { get; set; }
        [Required]
        public string Employee { get; set; }
        [Required]
        public ApprovalSchema Approval { get; set; }
    }
}
