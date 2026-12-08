using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using Microsoft.Data.SqlClient;
using UniversidadApp.Modelos;
using UniversidadApp.Repository;

namespace UniversidadApp.Repository
{
    public class EstudianteRepositorio : IEstudianteRepositorio
    {
        private readonly string _connString;

        public EstudianteRepositorio(string connString)
        {
            if (string.IsNullOrWhiteSpace(connString))
            {
                throw new ArgumentException("La cadena de conexión no puede estar vacía.", nameof(connString));
            }
            _connString = connString;
        }

        public List<Estudiante> BuscarPorNombre(string filtro)
        {
            throw new NotImplementedException();
        }

        public int Insertar(Estudiante estudiante)
        {
            throw new NotImplementedException();
        }

        public List<Estudiante> ObtenerTodos()
        {
            List<Estudiante> lista = new List<Estudiante>();

            using (SqlConnection conexion = new SqlConnection(_connString))
            {
                string query = "SELECT Id, Nombre, Apellido, Correo FROM Estudiante";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    conexion.Open();

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Estudiante
                            {
                                Id = (int)reader["Id"],
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Correo = reader["Correo"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }
    }
}


