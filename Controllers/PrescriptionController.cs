using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrescriptionApp.Data;
using PrescriptionApp.Models;

namespace PrescriptionApp.Controllers
{
    public class PrescriptionController : Controller
    {
        private readonly ApplicationDbContext _db;
        public PrescriptionController(ApplicationDbContext db) => _db = db;

        // GET: /Prescription/Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Action = "Add";
            var model = new Prescription { FillStatus = "New", RequestTime = DateTime.Now };
            return View("AddEdit", model);
        }

        // POST: /Prescription/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Prescription p)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Action = "Add";
                return View("AddEdit", p);
            }
            p.RequestTime = DateTime.Now;
            _db.Prescriptions.Add(p);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }

        // GET: /Prescription/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var prescription = await _db.Prescriptions.FindAsync(id);
            if (prescription == null) return RedirectToAction("Index", "Home");
            ViewBag.Action = "Edit";
            return View("AddEdit", prescription);
        }

        // POST: /Prescription/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Prescription form)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Action = "Edit";
                return View("AddEdit", form);
            }

            var prescription = await _db.Prescriptions.FindAsync(form.PrescriptionId);
            if (prescription == null) return RedirectToAction("Index", "Home");

            prescription.MedicationName = form.MedicationName;
            prescription.FillStatus = form.FillStatus;
            prescription.Cost = form.Cost;

            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }

        // GET: /Prescription/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var prescription = await _db.Prescriptions.FindAsync(id);
            if (prescription == null) return RedirectToAction("Index", "Home");
            return View(prescription);
        }

        // POST: /Prescription/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int PrescriptionId)
        {
            var prescription = await _db.Prescriptions.FindAsync(PrescriptionId);
            if (prescription != null)
            {
                _db.Prescriptions.Remove(prescription);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
