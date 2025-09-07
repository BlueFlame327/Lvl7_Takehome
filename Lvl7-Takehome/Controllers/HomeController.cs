using Lvl7_Takehome.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Lvl7_Takehome.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Lvl7_Takehome.Controllers
{
    public class HomeController(ILogger<HomeController> logger, ApplicationDBContext context) : Controller
    {
        private readonly ILogger<HomeController> _logger = logger;
        private readonly ApplicationDBContext _context = context;

        public IActionResult Index()
        {
            return View(_context.ActivityItems);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ActivityItem activity)
        {
            if (ModelState.IsValid)
            {
                _context.ActivityItems.Add(activity);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(activity);
        }

        public IActionResult Edit(int id)
        {
            ActivityItem currActivityItem = _context.ActivityItems.FirstOrDefault(p => p.Id == id);
            return View(currActivityItem);
        }

        [HttpPost]
        public IActionResult Edit(ActivityItem editedActivityItem)
        {
            if (ModelState.IsValid)
            {
                ActivityItem existing = _context.ActivityItems.FirstOrDefault(p => p.Id == editedActivityItem.Id);

                if (existing != null)
                {
                    existing.Name = editedActivityItem.Name;
                    existing.Date = editedActivityItem.Date;
                    _context.SaveChanges();

                    return RedirectToAction(nameof(Index));
                }
            }

            return View(editedActivityItem.Id);
        }
        public IActionResult Delete(int id)
        {
            return View(_context.ActivityItems.FirstOrDefault(p => p.Id == id));
        }

        [HttpPost]
        public IActionResult Delete(ActivityItem deletedActivityItem)
        {
            _context.ActivityItems.Remove(_context.ActivityItems.FirstOrDefault(p => p.Id == deletedActivityItem.Id));
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
