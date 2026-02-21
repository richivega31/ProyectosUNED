using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto.Entidades
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE SUCURSAL
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// Esta clase representa a una sucursal de la empresa AutoMarket. Contiene los atributos de IdSucursal, 
    /// NombreSucursal, Direccion, Telefono, Vendedor y EstadoSucursal.En este caso, el atributo Vendedor es 
    /// una referencia de un objeto Vendedor previamente almacenado, que representa al vendedor encargado de esa sucursal.
    /// También se incluye un método ToString() que devuelve el nombre de la sucursal, que será utilizado por el 
    /// ComboBox en la interfáz para asignar un vehúclo a una sucursal específica.
    /// </summary>
    public class Sucursal
    {

        public int IdSucursal { get; set; }

        public string NombreSucursal { get; set; }

        public string Direccion { get; set; }

        public string Telefono { get; set; }

        public Vendedor vendedor { get; set; }

        public bool EstadoSucursal { get; set; }

        public override string ToString()
        {
            return NombreSucursal;
        }

    }
}
