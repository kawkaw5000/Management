using Management.Models;
using Microsoft.AspNetCore.Mvc;
using Management.Data;
using Management.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Management;

namespace Management.Controllers
{
    [Authorize]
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
        [ValidateAntiForgeryToken]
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
                    DocumentDetails = "",
                    ReceivedBy = "",
                    Status = "",
                    Remarks = ""
                };

                _context.Documents.Add(newDocument);
                _context.SaveChanges();

                newDocument.TrackingNumber = newDocument.Id;
                _context.SaveChanges();
                TempData["TrackingNumber"] = newDocument.TrackingNumber;

                return RedirectToAction(nameof(Index));
            }

            return View(document);
        }

        // TABLE PAGE
        public IActionResult Index(string search)
        {
            var query = _context.Documents.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();

              
                query = query.Where(d =>
                    d.TrackingNumber.ToString().Contains(search) ||
                    (d.Department ?? "").ToLower().Contains(search) ||
                    (d.Employee ?? "").ToLower().Contains(search) ||
                    (d.Status ?? "").ToLower().Contains(search) ||
                    (d.Remarks ?? "").ToLower().Contains(search) ||
                    (d.DocumentDetails ?? "").ToLower().Contains(search) ||
                    (d.ReceivedBy ?? "").ToLower().Contains(search)
                );

                var list = query.ToList();

             
                list = list.Where(d =>
                    DocumentTypeConverter.ToText(d.DocumentType).ToLower().Contains(search) ||
                    ApprovalConverter.ToText(d.Approval).ToLower().Contains(search) ||
                    true 
                ).ToList();

                return View(list);
            }

            return View(query.ToList());
        }

        // EDIT PAGE
        [Authorize(Roles = "admin")]
        [HttpGet("Document/Edit/{documentId:int}")]
        public IActionResult Edit(int documentId)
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

        [HttpPost]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DocumentEditVm vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var doc = _context.Documents.FirstOrDefault(d => d.Id == vm.Id);
            if (doc == null) return NotFound();

            doc.Department = vm.Department;
            doc.DocumentType = vm.DocumentType;
            doc.Employee = vm.Employee;
            doc.Approval = vm.Approval;
            doc.TrackingNumber = vm.TrackingNumber;

            doc.DocumentDetails = vm.DocumentDetails ?? "";
            doc.ReceivedBy = vm.ReceivedBy ?? "";
            doc.Status = vm.Status ?? "";
            doc.Remarks = vm.Remarks ?? "";

            _context.Update(doc);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int documentId)
        {
            var document = _context.Documents.Find(documentId);
            if (document == null) return NotFound();

            _context.Documents.Remove(document);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        private int GenerateTrackingNumber()
        {
            if (!_context.Documents.Any())
                return 1001;

            return _context.Documents.Max(d => d.TrackingNumber) + 1;
        }

    }
}
