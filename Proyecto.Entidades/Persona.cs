using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto.Entidades
{
    /* UNED I CUATRIMESTRE 
 * PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE PERSONA
 * ESTUDIANTE: RICARDO VEGA ALFARO
 * FECHA:14/02/2026
 * 
 */
    /// <summary>
    /// Esta es la clase base que utilizaremos para represnetar a una persona. Contiene los atributos de 
    /// Identificacion, NombreCompleto y FechaNacimiento, que los heredan tanto la clase Cliente como la clase Empleado.
    /// Por eso se define la clase Persona con estos atributos, para evitar la repetición de código en las clases Cliente 
    /// y Empleado, que son las que heredan de esta clase base.
    /// </summary>
    public class Persona
    {
        

        public string Identificacion { get; set; }

        public string NombreCompleto { get; set; }

        public DateOnly FechaNacimiento { get; set; }

        public Persona() { }

        public Persona(string pIdentificacion, string pNombreCompleto,  DateOnly pFechaNacimiento)
        {
            Identificacion = pIdentificacion;
            NombreCompleto = pNombreCompleto;
            FechaNacimiento = pFechaNacimiento;
        }

    }
}
