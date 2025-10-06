using _2.BusinnesPruebaUsuario;
using _3.DataPruebaUsuario.Entitis;
using Microsoft.AspNetCore.Mvc;

namespace _1.PruebaUsuario.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuariosBussines _usuarios;

        public UsuarioController(UsuariosBussines usuarios)
        {
            _usuarios = usuarios;
        }

        /// <summary>
        /// Obtiene todos los usuarios.
        /// GET: api/usuario
        /// </summary>
        [HttpGet]
        public IActionResult GetAllUsuarios()
        {
            var usuarios = _usuarios.GetAllUsuarios();
            return Ok(usuarios);
        }

        /// <summary>
        /// Obtiene un usuario por Id.
        /// GET: api/usuario/{id}
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetUsuarioById(int id)
        {
            var usuario = _usuarios.GetUsuarioById(id);
            if (usuario == null)
                return NotFound($"No se encontró el usuario con Id = {id}");

            return Ok(usuario);
        }

        /// <summary>
        /// Inserta un nuevo usuario.
        /// POST: api/usuario
        /// </summary>
        [HttpPost]
        public IActionResult InsertUsuario([FromBody] Usuarios usuario)
        {
            if (usuario == null) return BadRequest("El usuario no puede ser nulo");

            var newId = _usuarios.InsertUsuario(usuario);
            return CreatedAtAction(nameof(GetUsuarioById), new { id = newId }, usuario);
        }

        /// <summary>
        /// Actualiza un usuario existente.
        /// PUT: api/usuario/{id}
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult UpdateUsuario(int id, [FromBody] Usuarios usuario)
        {
            if (usuario == null) return BadRequest("El usuario no puede ser nulo");

            usuario.Id = id;
            _usuarios.UpdateUsuario(usuario);
            return Ok("Usuario actualizado correctamente");
        }

        /// <summary>
        /// Elimina un usuario por Id.
        /// DELETE: api/usuario/{id}
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult DeleteUsuario(int id)
        {
            _usuarios.DeleteUsuario(id);
            return NoContent(); // 204 sin contenido
        }
    }
}
