using Microsoft.AspNetCore.Mvc;
using CampusAnnouncementsApp.Data;
using CampusAnnouncementsApp.Models;

namespace CampusAnnouncementsApp.Controllers
{
    public class AnnouncementsController : Controller
    {
        public IActionResult Index()
        {
            var announcements = AnnouncementRepository.Announcements;
            return View(announcements);
        }
    }
}
