using System.ComponentModel.DataAnnotations;
namespace Management.Models

{
    public enum DocumentTypeSchema { 
        PersonnelRequisition, 
        TrainingRequestForm,
        AbsentLetter,
        BudgetRequestLetter,
        ChangeScheduleLetter,
        JobOffer,
        PersonnelActionNotice
    }
    public enum ApprovalSchema
    {
        CampusDirector,
        OICCampusDirect,
        HRDirector,
        EVC,
        PresidentsOffice,
        Chancellor,
    }
    public class Document
    {
        public int Id { get; set; }

        public string Department { get; set; }
        public DocumentTypeSchema DocumentType { get; set; }
        public string Employee { get; set; }
        public ApprovalSchema Approval { get; set; }
        [Required]
        public int TrackingNumber { get; set; }
        public string DocumentDetails { get; set; }
        public string ReceivedBy { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
 
    }
}
