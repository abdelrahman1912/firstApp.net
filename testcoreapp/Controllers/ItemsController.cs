using Microsoft.AspNetCore.Mvc;
using testcoreapp.Data;
using testcoreapp.Models;
using testcoreapp.Repository.Base;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using Microsoft.AspNetCore.Authorization;

namespace testcoreapp.Controllers
{
    [Authorize]
    public class ItemsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public ItemsController(IUnitOfWork unitOfWork, IWebHostEnvironment hostingEnvironment)
        {
            _unitOfWork = unitOfWork;
            _hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var itemslist = _unitOfWork.items.FindAll();
            return View(itemslist);
        }

        // GET
        public IActionResult New()
        {
            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult New(Items item)
        {
            item.CreatedDate = DateTime.Now;

            if (!ModelState.IsValid)
                return View(item);

            string fileName = string.Empty;

            if (item.clintfile != null && item.clintfile.Length > 0)
            {
                string uploadDir = Path.Combine(_hostingEnvironment.WebRootPath, "images");

                if (!Directory.Exists(uploadDir))
                {
                    Directory.CreateDirectory(uploadDir);
                }

                fileName = Guid.NewGuid().ToString() + Path.GetExtension(item.clintfile.FileName);

                string filePath = Path.Combine(uploadDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    item.clintfile.CopyTo(stream);
                }

                item.Imagepath = fileName;
            }

            _unitOfWork.items.AddOne(item);
            _unitOfWork.commitchanges();

            TempData["successdata"] = "data added successfully";

            return RedirectToAction("Index");
        }

        // GET
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var itemFromDb = _unitOfWork.items.FindbyId(id.Value);
            return View(itemFromDb);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Items item)
        {
            item.CreatedDate = DateTime.Now;

            if (!ModelState.IsValid)
                return View(item);

            var itemFromDb = _unitOfWork.items.FindbyId(item.Id);

            if (itemFromDb == null)
                return NotFound();

           
            if (item.clintfile != null && item.clintfile.Length > 0)
            {
                string uploadDir = Path.Combine(_hostingEnvironment.WebRootPath, "images");

                if (!Directory.Exists(uploadDir))
                {
                    Directory.CreateDirectory(uploadDir);
                }

                if (!string.IsNullOrEmpty(itemFromDb.Imagepath))
                {
                    string oldPath = Path.Combine(uploadDir, itemFromDb.Imagepath);

                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(item.clintfile.FileName);
                string filePath = Path.Combine(uploadDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    item.clintfile.CopyTo(stream);
                }

                item.Imagepath = fileName;
            }
            else
            {
                item.Imagepath = itemFromDb.Imagepath;
            }

            _unitOfWork.items.UpdateOne(item);
            _unitOfWork.commitchanges();

            return RedirectToAction("Index");
        }

        // GET
        public IActionResult remove(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var itemFromDb = _unitOfWork.items.FindbyId(id.Value);
            return View(itemFromDb);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult removeitem(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var item = _unitOfWork.items.FindbyId(id.Value);

            if (item == null)
                return NotFound();

            _unitOfWork.items.DeleteOne(item);
            _unitOfWork.commitchanges();

            return RedirectToAction("Index");
        }
    }
}