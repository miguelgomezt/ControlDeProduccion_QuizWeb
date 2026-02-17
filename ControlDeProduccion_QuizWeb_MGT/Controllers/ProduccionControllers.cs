using ControlDeProduccion_QuizWeb_MGT.Models;
using ControlDeProduccion_QuizWeb_MGT.Service;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;

namespace ControlDeProduccion_QuizWeb_MGT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProduccionControllers : ControllerBase
    {
        private readonly ProduccionService _service; 

        public ProduccionControllers(ProduccionService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var produccion = _service.GetAll();
            return Ok(produccion); 
        }

        [HttpGet]
        public IActionResult Get(Guid id)
        {
            var produccion = _service.GetById(id);
            if(produccion == null)
                return NotFound();
            return Ok(produccion);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Produccion produccion)
        {
            var nueva = _service.Create(produccion);
            return CreatedAtAction(nameof(GetById), new { id = nueva.id_produccion }, nueva);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] Produccion produccion)
        {
            try
            {
                var ProduccionActualizada = _service.Update(id, produccion);
                if (produccion == null)
                    return NotFound();
                return Ok(ProduccionActualizada); 
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);  
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                var EliminarProduccion = _service.Delete(id);
                if (EliminarProduccion == null)
                    return NotFound();
                return NoContent(); 
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); 
            }
        }

        [HttpPatch("{id}/ChangeStatus")]
        public IActionResult ChangeStatus(Guid id)
        {
            return _service.ChangeStatus(id) ? Ok("Se cambio el estado de la produccion") : NotFound(); 
        }

    }
}


