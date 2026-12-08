using System;
using System.Collections.Generic;
using System.Text;
using UniversidadApp.Modelos;

namespace UniversidadApp.Repository
{
    public interface IEstudianteRepositorio
    {
        List<Estudiante> ObtenerTodos();
        List<Estudiante> BuscarPorNombre(string filtro);
        int Insertar(Estudiante estudiante);
    }
}
