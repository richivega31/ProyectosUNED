using Proyecto.AccesoDatos;
using Proyecto.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto.Negocio
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE VEHÍCULO LÓGICA DE NEGOCIO
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// En esta clase se encuentra la lógica de negocio para el manejo de los vehículos, como el método para agregar un vehículo con las 
    /// validaciones de la existencia previa de una categoría, el llenado obligatorio de los campos de Marca, Modelo y Precio. 
    /// En este caso, la validación del duplicado de un vehículo se hace con la Marca, Modelo y Año. Además, se valida que la base de datos no se 
    /// encuentre llena. Por último, se incluyó un método que devuelve la lista de los vehículos registrados.
    /// </summary>
    public class VehiculoN
    {

        public bool AgregarVehiculos (Vehiculo pVehiculo)
        {
            if (DataAcces.CantidadCategoria() ==0)
            {
                throw new Exception("Debe registrar al menos una categoría antes de registrar un vehículo");
            }
            
            if (pVehiculo == null) return false;

            if (string.IsNullOrEmpty(pVehiculo.Marca))
            {
                throw new Exception("Debe escribir la marca del vehículo.");
            }

            if (string.IsNullOrEmpty(pVehiculo.Modelo))
            {
                throw new Exception("Debe escribir el modelo del vehículo.");
            }

            if(pVehiculo.precio <= 0)
            {
                throw new Exception("El precio del vehículo debe ser mayor a 0");
            }

            Vehiculo[] listaVehiculos = DataAcces.ListarVehiculos();

            for (int i = 0; i < DataAcces.CantidadVehiculos(); i++)
            {
                if (listaVehiculos[i].Marca.ToUpper() == pVehiculo.Marca.ToUpper() && listaVehiculos[i].Modelo.ToUpper() == pVehiculo.Modelo.ToUpper() && listaVehiculos[i].Año == pVehiculo.Año)
                {
                    throw new Exception("Este vehículo ya existe.");
                }
            }

            if (DataAcces.CantidadVehiculos() == listaVehiculos.Length)
            {
                throw new Exception("La base de datos de vehículos, está llena.");
            }

            return DataAcces.AgregarVehiculo(pVehiculo);

        }
        public int CantidadVehiculos()
        {
            return DataAcces.CantidadVehiculos();
        }

        public Vehiculo[] ListarVehiculos()
        {
            return DataAcces.ListarVehiculos();
        }

    }
}
