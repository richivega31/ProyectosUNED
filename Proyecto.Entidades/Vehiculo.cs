using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto.Entidades
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE VEHÍCULO
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// Representa a un vehículo disponible en el sistema. Contiene los get y set para los atributos IdVehiculo, Marca, 
    /// Modelo, Año, Precio, Categoria y Estado. En este caso, el atributo Categoria es una refencia del objeto CategoríaVehiculo
    /// previamente almacenado. El método ToString() de esta clase devielve una cadena con la marca, modelo y año del vehículo, 
    /// que será utilizado en el ComboBox de la interfaz para asignar un vehículo a una sucursal específica. En este caso se incluyó
    /// más de un atributo para identificar el vehículo, yaque puede haber más de un modelo de una marca específica, o más de un año para 
    /// un modelo específico.
    /// </summary>
    public class Vehiculo
    {

        public int IdVehiculo { get; set; }

        public string Marca { get; set; }

        public string Modelo { get; set; }

        public int Año { get; set; }

        public int precio { get; set; }

        public CategoriaVehiculo categoria { get; set; }

        public string Estado { get; set; }

        public override string ToString()
        {
            return Marca + "-" + Modelo + "-" + Año;
        }



    }
}
