using CONTACTS_.Models;
using CONTACTS_.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Linq;

namespace CONTACTS_.Controllers
{
    public class ContactController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public ContactController(IWebHostEnvironment env)
        {
            _env = env;
        }

        public IActionResult Index(string SearchText)
        {
            var contacts = ContactRepository.contacts;

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var filtered = new List<Contact>();

                foreach (var c in contacts)
                {
                    string data = $"{c.Name} {c.Lastname} {c.Number} {c.Email}";

                    if (data.ToLower().Contains(SearchText.ToLower()))
                    {
                        filtered.Add(c);
                    }
                }

                contacts = filtered;
            }

            return View(contacts);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Contact contact, IFormFile Photo)
        {
            if (!ModelState.IsValid)
                return View(contact);

            if (Photo != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "images/contacts");

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(Photo.FileName);

                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    Photo.CopyTo(stream);
                }

                contact.PhotoPath = fileName;
            }

            contact.Id = ContactRepository.contacts.Max(c => c.Id) + 1;

            ContactRepository.AddContact(contact);

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var contact = ContactRepository.GetDetails(id);

            if (contact == null)
                return NotFound();

            return View(contact);
        }

        [HttpPost]
        public IActionResult Edit(Contact contact, IFormFile Photo)
        {
            if (!ModelState.IsValid)
                return View(contact);

            if (Photo != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "images/contacts");

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(Photo.FileName);

                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    Photo.CopyTo(stream);
                }

                contact.PhotoPath = fileName;
            }

            ContactRepository.EditContact(contact);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            ContactRepository.DeleteContact(id);
            return RedirectToAction("Index");
        }
    }
}