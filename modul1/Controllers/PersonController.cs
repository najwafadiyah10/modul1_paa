using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using modul1.Contexts;
using modul1.Models;

namespace modul1.Controllers
{
    public class PersonController : Controller
    {
        public string __constr;
        public PersonController(IConfiguration configuration)
        {
            __constr = configuration.GetConnectionString("WebApiDatabase");
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet ("api/person")]
        [Authorize(Roles = "user, admin")]
        public ActionResult<Person> ListPerson()
        {
            PersonContext context = new PersonContext(this.__constr);
            List<Person> ListPerson = context.ListPerson();
            return Ok(ListPerson);
        }

        [HttpPost("api/person")]
        [Authorize(Roles = "admin")]
        public ActionResult CreatePerson(Person person)
        {
            PersonContext context = new PersonContext(this.__constr);
            context.AddPerson(person);
            return Ok();
        }

        [HttpPut("api/person/{id}")]
        [Authorize(Roles = "admin")]
        public ActionResult UpdatePerson(int id, Person person)
        {
            PersonContext context = new PersonContext(this.__constr);
            context.UpdatePerson(id, person);
            return Ok();
        }

        [HttpDelete("api/person/{id}")]
        [Authorize(Roles = "admin")]
        public ActionResult DeletePerson(int id)
        {
            PersonContext context = new PersonContext(this.__constr);
            context.DeletePerson(id);
            return Ok();
        }

        //[HttpGet("api/person/{id}")]
        //public ActionResult<Person> GetPersonById(int id)
        //{
        //    PersonContext context = new PersonContext(this.__constr);
        //    var listPerson = context.ListPerson();
        //    var person = listPerson.FirstOrDefault(p => p.id_person == id);

        //    if (person == null)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(person);
        //}
    }
}

//tambahin try catch kalau misal gak bisa ngambil datanya