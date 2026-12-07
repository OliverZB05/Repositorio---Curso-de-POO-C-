using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace Clases
{
    public class Serializadora
    {
        public static void EscribirXML(List<Alumno> lista, string path)
        {
            if (lista == null)
            {
                throw new ArgumentNullException(nameof(lista), "La lista de alumnos no puede ser nula.");
            }

            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("La ruta de destino no puede estar vacía.", nameof(path));
            }

            try
            {
                using (StreamWriter sw = new StreamWriter(path))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Alumno>));
                    serializer.Serialize(sw, lista);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new Exception("No tiene permisos para escribir en la ruta especificada: " + ex.Message, ex);
            }
            catch (IOException ex)
            {
                throw new Exception("Error de entrada/salida al guardar el archivo XML: " + ex.Message, ex);
            }
            catch (InvalidOperationException ex)
            {
                throw new Exception("Error durante la serialización XML: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado al escribir el archivo XML: " + ex.Message, ex);
            }
        }

        public static List<Alumno> LeerXML(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("La ruta de origen no puede estar vacía.", nameof(path));
            }

            if (!File.Exists(path))
            {
                throw new FileNotFoundException("El archivo XML especificado no existe.", path);
            }

            try
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Alumno>));
                    List<Alumno>? resultado = serializer.Deserialize(sr) as List<Alumno>;
                    return resultado ?? new List<Alumno>();
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new Exception("No tiene permisos para leer el archivo XML: " + ex.Message, ex);
            }
            catch (IOException ex)
            {
                throw new Exception("Error de entrada/salida al leer el archivo XML: " + ex);
            }
            catch (InvalidOperationException ex)
            {
                throw new Exception("El archivo XML no tiene un formato válido para alumnos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado al leer el archivo XML: " + ex.Message, ex);
            }
        }
    }
}