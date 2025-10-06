using _3.DataPruebaUsuario;
using _3.DataPruebaUsuario.Entitis;

namespace _2.BusinnesPruebaUsuario
{
    public class UsuariosBussines
    {
        private readonly UsuarioDB _usuarioDB;

        public UsuariosBussines(UsuarioDB usuarioDB)
        {
            _usuarioDB = usuarioDB;
        }

        /// <summary>
        /// Devuelve todos los usuarios.
        /// </summary>
        public List<Usuarios> GetAllUsuarios()
        {
            return _usuarioDB.GetAllUsuarios();
        }

        /// <summary>
        /// Devuelve un usuario por su Id.
        /// </summary>
        public Usuarios? GetUsuarioById(int id)
        {
            return _usuarioDB.GetUsuarioById(id);
        }

        /// <summary>
        /// Inserta un nuevo usuario y devuelve el Id generado.
        /// </summary>
        public int InsertUsuario(Usuarios usuario)
        {
            return _usuarioDB.InsertUsuario(usuario);
        }

        /// <summary>
        /// Actualiza un usuario existente.
        /// </summary>
        public void UpdateUsuario(Usuarios usuario)
        {
            _usuarioDB.UpdateUsuario(usuario);
        }

        /// <summary>
        /// Elimina un usuario por Id.
        /// </summary>
        public void DeleteUsuario(int id)
        {
            _usuarioDB.DeleteUsuario(id);
        }
    }
}
