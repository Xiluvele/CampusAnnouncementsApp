using CampusAnnouncementsApp.Models;

namespace CampusAnnouncementsApp.Data
{
    public class AnnouncementRepository
    {
        public static List<Announcement> Announcements = new List<Announcement>
        {
          new Announcement
          {
             Id = 1,
             Title = "Exam Schedule Released",
            Message = "The exam schedule for the upcoming semester has been released. Please check the university portal for details.",
            DatePosted = DateTime.Now.AddDays(-2)
          },
            new Announcement
            {
                 Id = 2,
                 Title = "Campus Maintenance",
                Message = "There will be scheduled maintenance on the campus network this weekend. Expect intermittent connectivity.",
                DatePosted = DateTime.Now.AddDays(-1)
            },
                new Announcement
                {
                    Id = 3,
                    Title = "New Library Hours",
                    Message = "The library will now be open from 8 AM to 10 PM on weekdays and 10 AM to 6 PM on weekends.",
                    DatePosted = DateTime.Now
                }
        };
    }
}
