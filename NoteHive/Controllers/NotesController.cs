using Microsoft.AspNetCore.Mvc;
using NoteHive.Data;
using NoteHive.Models;

namespace NoteHive.Controllers
{
    public class NotesController : Controller
    {
        private readonly NoteContext _context;
        private readonly IWebHostEnvironment _env;

        public NotesController(NoteContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Notes
        // View all notes
        public IActionResult Index()
        {
            var notes = _context.Notes.ToList();
            return View("notelist", notes); // Use NoteList.cshtml explicitly
        }

        // GET: /Notes/Create
        // Show form to add new note
        public IActionResult Create()
        {
            return View("AddNotes"); // Use AddNotes.cshtml explicitly
        }

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Note note, IFormFile? pdfFile)
{
    if (ModelState.IsValid)
    {
        string? relativePath = null;

        if (pdfFile != null && pdfFile.Length > 0)
        {
            // ✅ Ensure uploads folder exists under wwwroot
            var uploadDir = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploadDir))
                Directory.CreateDirectory(uploadDir);

            // ✅ Create unique filename
            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(pdfFile.FileName);
            var filePath = Path.Combine(uploadDir, uniqueFileName);

            // ✅ Save file to disk
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                pdfFile.CopyTo(stream);
            }

            // ✅ Save relative path (no leading slash, so it's consistent)
            relativePath = Path.Combine("uploads", uniqueFileName).Replace("\\", "/");
        }

        // ✅ Save note with or without file path
        note.FilePath = relativePath; // null if no file
        _context.Notes.Add(note);
        _context.SaveChanges();

        return RedirectToAction("Index", "Notes");
    }

    return View("AddNotes", note);
}


        // Download PDF
        public IActionResult Download(int id)
        {
            var note = _context.Notes.Find(id);
            if (note == null) return NotFound();

            var filePath = Path.Combine(_env.WebRootPath, note.FilePath.TrimStart('/'));
            if (!System.IO.File.Exists(filePath)) return NotFound();

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/pdf", Path.GetFileName(filePath));
        }
    }
}
