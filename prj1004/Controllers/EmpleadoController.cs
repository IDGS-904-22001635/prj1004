using Microsoft.AspNetCore.Mvc;
using prj1004.Data;
using prj1004.Models.catEmpelados;

namespace prj1004.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadoController : ControllerBase
    {
        private readonly clsCatEmpleadosData _objEmpleadoData;

        public EmpleadoController(clsCatEmpleadosData empleadosData)
        {
            _objEmpleadoData = empleadosData;
        }

        // GET: api/Empleado
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var lista = await _objEmpleadoData.ListaEmpleados();
            return Ok(lista);
        }

        // GET: api/Empleado/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var empleado = await _objEmpleadoData.ObtenerEmpleado(id);
            if (empleado == null)
                return NotFound(new { mensaje = "Empleado no encontrado" });
            return Ok(empleado);
        }

        // POST: api/Empleado
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] clsCatEmpleados empleado)
        {
            if (empleado == null)
                return BadRequest(new { mensaje = "El empleado no puede ser nulo" });

            try
            {
                bool resultado = await _objEmpleadoData.CrearEmpleado(empleado);
                if (!resultado)
                    return Ok(new { mensaje = "Empleado creado" });

                // 201 Created con ubicación del recurso
                return CreatedAtAction(nameof(Obtener), new { id = empleado.intIdEmpleado },
                    new { mensaje = "Empleado creado correctamente", empleado });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Error en servidor: {ex.Message}" });
            }
        }

        // PUT: api/Empleado/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] clsCatEmpleados empleado)
        {
            if (empleado == null || id != empleado.intIdEmpleado)
                return BadRequest(new { mensaje = "El ID no coincide o el objeto está vacío" });

            try
            {
                bool resultado = await _objEmpleadoData.EditarEmpleado(empleado);
                if (!resultado)
                    return Ok(new { mensaje = "Empleado actualizado correctamente", empleado });

                return Ok(new { mensaje = "Empleado actualizado correctamente", empleado });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Error en servidor: {ex.Message}" });
            }
        }

        // DELETE: api/Empleado/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                bool resultado = await _objEmpleadoData.EliminarEmpleado(id);
                if (!resultado)
                    return Ok(new { mensaje = "Empleado eliminado de manera logica:", id  });

                return Ok(new { mensaje = "Empleado eliminado correctamente" });
                // O si quieres sin mensaje: return NoContent(); // 204
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Error en servidor: {ex.Message}" });
            }
        }
    }
}
