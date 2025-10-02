using Microsoft.AspNetCore.Mvc;
using PeopleManager.Ui.Mvc.Models;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var people = GetPeople();
            return View(people);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        private IList<Person> GetPeople()
        {
            var people = new List<Person>
            {
                new Person
                {
                    FirstName = "Alice",
                    LastName = "Johnson",
                    Email = "alice.johnson@example.com"
                },
                new Person
                {
                    FirstName = "Bob",
                    LastName = "Smith"
                    // No Email provided → stays null
                },
                new Person
                {
                    FirstName = "Charlie",
                    LastName = "Brown",
                    Email = "charlie.brown@example.org"
                },
                new Person
                {
                    FirstName = "Diana",
                    LastName = "Miller"
                    // Email omitted → null
                }
            };

            return people;
        }
    }
}
