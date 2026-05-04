using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using יומן.Models;

namespace יומן.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private static List<Event> events = new List<Event>
            {
            new Event
            {
                Id = 1,
                UserId = 1,
                Title = "פגישה ראשונה",
                Description = "בדיקת מערכת",
                EventDate = DateTime.Today.AddDays(1),
                EventType = 0,
                IsDone = false
            },
            new Event
            {
                Id = 2,
                UserId = 1,
                Title = "משימה ישנה",
                Description = "צריך לבדוק UI",
                EventDate = DateTime.Today.AddDays(-1),
                EventType = 1,
                IsDone = false
            },
            new Event
            {
                Id = 3,
                UserId = 2,
                Title = "ישנה",
                Description = " לבדוק UI",
                EventDate = DateTime.Today.AddDays(-2),
                EventType = 1,
                IsDone = false
            },
            new Event
            {
                Id = 4,
                UserId = 3,
                Title = "משתמש שלוש",
                Description = "תעבוד קשה!!! ",
                EventDate = DateTime.Today.AddDays(-10),
                EventType = 1,
                IsDone = false
            }
        };

        [HttpGet]
        public IActionResult GetByUser(int userId)
        {
            var userEvents = events.Where(e => e.UserId == userId);
            return Ok(userEvents);
        }
        [HttpPost]
        public IActionResult Add(Event ev)
        {
            // 1. בדיקות חובה
            if (string.IsNullOrWhiteSpace(ev.Title))
                return BadRequest("Title is required");

            if (ev.UserId <= 0)
                return BadRequest("UserId is required");

            if (ev.EventDate < DateTime.Today)
                return BadRequest("Event date must be today or future");

            // 2. ברירת מחדל
            ev.IsDone = false;

            // 3. יצירת ID
            ev.Id = events.Count + 1;

            // 4. הוספה לרשימה
            events.Add(ev);

            return Ok(ev);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Event updated)
        {
            var ev = events.FirstOrDefault(e => e.Id == id);

            if (ev == null)
                return NotFound("Event not found");

            // עדכון שדות חשובים
            ev.Title = updated.Title;
            ev.Description = updated.Description;
            ev.EventDate = updated.EventDate;
            ev.EventType = updated.EventType;
            ev.IsDone = updated.IsDone;

            return Ok(ev);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var ev = events.FirstOrDefault(e => e.Id == id);

            if (ev == null)
                return NotFound("Event not found");

            events.Remove(ev);

            return Ok("Deleted successfully");
        }
    }
}
