using System;
using System.Collections.Generic;
using System.Text;



namespace Proyecto.Entidades
{
    /* UNED I CUATRIMESTRE 
 * PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE VENDEDOR
 * ESTUDIANTE: RICARDO VEGA ALFARO
 * FECHA:14/02/2026
 * 
 */
    /// <summary>
    /// En esta clase se define a la clase Vendedor, que hereda de la clase Persona. Contiene los atributos IdVendedor, FechaIngreso y Telefono.
    /// También se incluye el método ToString() que devuelve el nombre del vendedor que se utilizará para el ComboBox de la interfáz 
    /// del formulario de sucursal, para asignar un vendedor encargado a una sucursal espedífica. 
    /// </summary>
    public class Vendedor : Persona
    {

        public int IdVendedor { get; set; }

        public DateOnly FechaIngreso { get; set; }

        public string Telefono { get; set; }

        public override string ToString()
        {
            return NombreCompleto;
        }


    }
}
