using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto.Entidades
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE CATEGORIA VEHICULO
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// Esta clase representa la categoría de vehículo, en la cual se definen las propiedades IdCategoria, NombreCategoria y Descripcion, 
    /// con su respectivo get y set. Además, se sobrescribe el método ToString() para retornar el nombre de la categoría del vehículo que
    /// se utilizará para mostrar en el nombre de la categoría en los ComboBox de los formularios de registro de vehículos.
    /// </summary>
    public class CategoriaVehiculo
    {

        public int IdCategoria { get; set; }

        public string NombreCategoria { get; set; }

        public string Descripcion { get; set; }

        public override string ToString()
        {
            return NombreCategoria;
        }
    }
}
