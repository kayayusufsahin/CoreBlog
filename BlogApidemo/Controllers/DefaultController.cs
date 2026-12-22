using BlogApidemo.dataAccsesslayer;
using Microsoft.AspNetCore.Mvc;

namespace BlogApidemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DefaultController : ControllerBase
    {
        private readonly context _c;

        public DefaultController(context c)
        {
            _c = c;
        }

        [HttpGet]
        public IActionResult çalışanlist() => Ok(_c.çalışans.ToList());

        [HttpGet("{id}")]
        public IActionResult çalışangetir(int id)
        {
            var item = _c.çalışans.Find(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public IActionResult çalışanekle(çalışan çalışan)
        {
            _c.Add(çalışan);
            _c.SaveChanges();
            return CreatedAtAction(nameof(çalışangetir), new { id = çalışan.ID }, çalışan);
        }

        [HttpPut]
        public IActionResult çalışangüncelle(çalışan çalışans)
        {
            var item = _c.çalışans.Find(çalışans.ID);
            if (item == null) return NotFound();
            item.Name = çalışans.Name;
            _c.SaveChanges();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public IActionResult çalışansil(int id)
        {
            var item = _c.çalışans.Find(id);
            if (item == null) return NotFound();
            _c.Remove(item);
            _c.SaveChanges();
            return NoContent();
        }
    }
}
