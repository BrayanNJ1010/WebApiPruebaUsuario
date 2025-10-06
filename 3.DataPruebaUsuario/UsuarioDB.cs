using _3.DataPruebaUsuario.Entitis;
using Microsoft.Data.SqlClient;
using System.Data;

namespace _3.DataPruebaUsuario
{
    public class UsuarioDB
    {
        private readonly string _connectionString;

        public UsuarioDB(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Consulta todos los usuarios de la base de datos (usa SP).
        /// </summary>
        public List<Usuarios> GetAllUsuarios()
        {
            var usuarios = new List<Usuarios>();

            using (var cn = new SqlConnection(_connectionString))
            {
                cn.Open();
                var command = new SqlCommand("SP_Usuarios_CRUD", cn);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Accion", "SELECT");

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        usuarios.Add(new Usuarios()
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString()!,
                            FechaNacimiento = Convert.ToDateTime(reader["FechaNacimiento"]),
                            Sexo = reader["Sexo"].ToString()![0]
                        });
                    }
                }
            }

            return usuarios;
        }

        /// <summary>
        /// Inserta un nuevo usuario en la base de datos (usa SP).
        /// </summary>
        public int InsertUsuario(Usuarios usuario)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                cn.Open();
                var command = new SqlCommand("SP_Usuarios_CRUD", cn);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@Accion", "INSERT");
                command.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                command.Parameters.AddWithValue("@FechaNacimiento", usuario.FechaNacimiento);
                command.Parameters.AddWithValue("@Sexo", usuario.Sexo);

                // Recupera el Id recién insertado (SCOPE_IDENTITY en el SP)
                var result = command.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }

        /// <summary>
        /// Actualiza un usuario existente en la base de datos (usa SP).
        /// </summary>
        public void UpdateUsuario(Usuarios usuario)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                cn.Open();
                var command = new SqlCommand("SP_Usuarios_CRUD", cn);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@Accion", "UPDATE");
                command.Parameters.AddWithValue("@Id", usuario.Id);
                command.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                command.Parameters.AddWithValue("@FechaNacimiento", usuario.FechaNacimiento);
                command.Parameters.AddWithValue("@Sexo", usuario.Sexo);

                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Elimina un usuario de la base de datos por su Id (usa SP).
        /// </summary>
        public void DeleteUsuario(int id)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                cn.Open();
                var command = new SqlCommand("SP_Usuarios_CRUD", cn);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@Accion", "DELETE");
                command.Parameters.AddWithValue("@Id", id);

                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Consulta un usuario por su Id (usa SP).
        /// </summary>
        public Usuarios? GetUsuarioById(int id)
        {
            Usuarios? usuario = null;

            using (var cn = new SqlConnection(_connectionString))
            {
                cn.Open();
                var command = new SqlCommand("SP_Usuarios_CRUD", cn);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@Accion", "SELECTBYID");
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        usuario = new Usuarios()
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString()!,
                            FechaNacimiento = Convert.ToDateTime(reader["FechaNacimiento"]),
                            Sexo = reader["Sexo"].ToString()![0]
                        };
                    }
                }
            }

            return usuario;
        }
    }
}
