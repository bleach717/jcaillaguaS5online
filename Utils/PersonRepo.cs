using jcaillaguaS5online.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jcaillaguaS5online.Utils
{
    public class PersonRepo
    {
        string dbRuta;
        private SQLiteConnection conn;
        public string mensaje { get; set; }

        public void init()
        {
            if (conn != null)
                return;
            conn = new(dbRuta);
            conn.CreateTable<Persona>();
        }
        public PersonRepo(string ruta)
        {
            dbRuta = ruta;

        }
        //CRUD
        public void AddNewPerson(string _nombre)
        {
            int result = 0;
            try
            {
                init();
                if (string.IsNullOrEmpty(_nombre))
                    throw new Exception("El nombre es requerido");
                Persona persona = new() { Name = _nombre };
                result = conn.Insert(persona);
                mensaje = string.Format("Dato ingresado correctamente ", result, _nombre);
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error: " + ex.Message);

            }
        }

        //Mostrar

        public List<Persona> GetAllPeople()
        {
            try
            {
                init();
                return conn.Table<Persona>().ToList();
                mensaje = string.Format("Elementos listados");
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error: " + ex.Message);
            }
            return new List<Persona>();
        }

        // UPDATE
        public void ActualizarPerson(int id, string nuevoNombre)
        {
            try
            {
                init();

                var persona = conn.Table<Persona>().FirstOrDefault(p => p.Id == id);
                if (persona == null)
                    throw new Exception("No se encontró la persona con el ID especificado.");

                if (string.IsNullOrWhiteSpace(nuevoNombre))
                    throw new Exception("El nuevo nombre no puede estar vacío.");

                persona.Name = nuevoNombre.Trim();
                int result = conn.Update(persona);
                mensaje = $"Registro actualizado correctamente ({result} fila(s)).";
            }
            catch (Exception ex)
            {
                mensaje = $"Error al actualizar: {ex.Message}";
            }
        }

        // DELETE
        public void EliminarPerson(int id)
        {
            try
            {
                init();

                var persona = conn.Table<Persona>().FirstOrDefault(p => p.Id == id);
                if (persona == null)
                    throw new Exception("No se encontró la persona con el ID especificado.");

                int result = conn.Delete(persona);
                mensaje = $"Registro eliminado correctamente ({result} fila(s)).";
            }
            catch (Exception ex)
            {
                mensaje = $"Error al eliminar: {ex.Message}";
            }
        }
    }
}
