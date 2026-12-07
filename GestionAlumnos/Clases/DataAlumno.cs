using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace Clases
{
    public class DataAlumno
    {
        private readonly string connectionString;

        public DataAlumno()
            : this("server=localhost; database=escuela; user id=root; password=MySQL1593572684;")
        {
        }

        public DataAlumno(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(connectionString);
        }

        public List<Alumno> SeleccionarAlumnos()
        {
            List<Alumno> lista = new List<Alumno>();

            try
            {
                using (MySqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    string query = "SELECT legajo, nombre, apellido, nota FROM Alumnos ORDER BY legajo;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Alumno alumno = new Alumno(
                                reader.GetInt32("legajo"),
                                reader.GetString("nombre"),
                                reader.GetString("apellido"),
                                Convert.ToDouble(reader["nota"])
                            );
                            lista.Add(alumno);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error al conectar o consultar los alumnos en MySQL: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado al obtener los alumnos: " + ex.Message, ex);
            }

            return lista;
        }

        public int InsertarAlumno(Alumno alumno)
        {
            if (alumno == null)
            {
                throw new ArgumentNullException(nameof(alumno), "El alumno no puede ser nulo.");
            }

            try
            {
                using (MySqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    string query = "INSERT INTO Alumnos (nombre, apellido, nota) VALUES (@nombre, @apellido, @nota); SELECT LAST_INSERT_ID();";

                    using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", alumno.Nombre);
                        cmd.Parameters.AddWithValue("@apellido", alumno.Apellido);
                        cmd.Parameters.AddWithValue("@nota", alumno.Nota);

                        object? resultado = cmd.ExecuteScalar();
                        int legajoGenerado = Convert.ToInt32(resultado);
                        alumno.Legajo = legajoGenerado;
                        return legajoGenerado;
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error de MySQL al insertar el alumno: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado al insertar el alumno: " + ex.Message, ex);
            }
        }

        public int ModificarAlumno(Alumno alumno)
        {
            if (alumno == null)
            {
                throw new ArgumentNullException(nameof(alumno), "El alumno no puede ser nulo.");
            }

            try
            {
                using (MySqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    string query = "UPDATE Alumnos SET nombre = @nombre, apellido = @apellido, nota = @nota WHERE legajo = @legajo;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", alumno.Nombre);
                        cmd.Parameters.AddWithValue("@apellido", alumno.Apellido);
                        cmd.Parameters.AddWithValue("@nota", alumno.Nota);
                        cmd.Parameters.AddWithValue("@legajo", alumno.Legajo);

                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error de MySQL al modificar el alumno: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado al modificar el alumno: " + ex.Message, ex);
            }
        }

        public int EliminarAlumno(int legajo)
        {
            try
            {
                using (MySqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    string query = "DELETE FROM Alumnos WHERE legajo = @legajo;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@legajo", legajo);
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error de MySQL al eliminar el alumno: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado al eliminar el alumno: " + ex.Message, ex);
            }
        }
    }
}