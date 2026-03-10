using Management.Models;
using Microsoft.AspNetCore.Mvc;
using Management.Data;
using Management.Models.ViewModels;

namespace Management.Controllers
{
    public class DocumentController : Controller
    {
        private readonly AppDbContext _context;
        public DocumentController(AppDbContext context)
        {
            _context = context;
        }

        // FORM PAGE
        public IActionResult Create()
        {
             return View();
        }
        [HttpPost]
        public IActionResult Create(CreateDocumentViewModel document)
        {
            if (ModelState.IsValid)

            {
                var newDocument = new Document
                {
                    Department = document.Department,
                    DocumentType = document.DocumentType,
                    Employee = document.Employee,
                    Approval = document.Approval,
                    TrackingNumber = 0,
                    DocumentDetails = "",
                    ReceivedBy = "",
                    Status = "",
                    Remarks = "",

                };
                _context.Documents.Add(newDocument);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(document);
        }
        // TABLE PAGE
        public IActionResult Index(string search)
        {
            var documents = _context.Documents.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                documents = documents.Where(d =>
                    d.Department.Contains(search) ||
                    d.Employee.Contains(search) ||
                    d.Status.Contains(search) ||
                    d.Remarks.Contains(search) ||
                    d.DocumentDetails.Contains(search) ||
                    d.ReceivedBy.Contains(search) ||
                    d.DocumentType.ToString().Contains(search) ||
                    d.Approval.ToString().Contains(search)
                );
            }

            return View(documents.ToList());
        }

        // EDIT PAGE

        // GET
        [HttpGet("Document/Edit/{documentId:int}")]
        public IActionResult Edit(int documentId) // /Documents/Edit/{DocumentId}
        {
            var doc = _context.Documents.FirstOrDefault(d => d.Id == documentId);
            if (doc == null) return NotFound();

            var vm = new DocumentEditVm
            {
                Id = doc.Id,
                Department = doc.Department,
                DocumentType = doc.DocumentType,
                Employee = doc.Employee,
                Approval = doc.Approval,
                TrackingNumber = doc.TrackingNumber,
                DocumentDetails = doc.DocumentDetails,
                ReceivedBy = doc.ReceivedBy,
                Status = doc.Status,
                Remarks = doc.Remarks
            };

            return View(vm);
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DocumentEditVm vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var doc = _context.Documents.FirstOrDefault(d => d.Id == vm.Id);
            if (doc == null) return NotFound();

            // Required fields
            doc.Department = vm.Department;
            doc.DocumentType = vm.DocumentType;
            doc.Employee = vm.Employee;
            doc.Approval = vm.Approval;
            doc.TrackingNumber = vm.TrackingNumber;

            // Optional fields
            doc.DocumentDetails = vm.DocumentDetails ?? "";
            doc.ReceivedBy = vm.ReceivedBy ?? "";
            doc.Status = vm.Status ?? "";
            doc.Remarks = vm.Remarks ?? "";

            _context.Update(doc);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
