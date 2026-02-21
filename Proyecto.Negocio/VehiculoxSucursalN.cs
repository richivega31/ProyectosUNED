using Proyecto.AccesoDatos;
using Proyecto.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

/* UNED I CUATRIMESTRE 
 * PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE PERSONA
 * ESTUDIANTE: RICARDO VEGA ALFARO
 * FECHA:14/02/2026
 * 
 */

namespace Proyecto.Negocio
{
    /* UNED I CUATRIMESTRE 
 * PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE VEHÍCULO POR SUCURSAL LÓGICA DE NEGOCIO
 * ESTUDIANTE: RICARDO VEGA ALFARO
 * FECHA:14/02/2026
 * 
 */
    /// <summary>
    /// En esta clase se encuentra la lógica de negocio para el manejo de los vehículos por sucursal, como el método para asignar 
    /// un vehículo a una sucursal esécífica con las validaciones de ingreso de sucursales y vehículos validos y el llenado obligatorio 
    /// del campo de cantidad. Además, se valída que la sucursal se encuentre activa. También se incluye el método que permite agregar dos veces
    /// el mismo vehículo a la misma sucursal, pero en este caso, suma las cantidades en vez de crear un registro nuevo. Por último, se incluyó 
    /// un método que devuelve la lista de los vehículos por sucursal registrados.
    /// </summary>
    public class VehiculoxSucursalN
    {

        public bool AgregarUbicacion (VehiculoXSucursal pUbicacion)
        {
            if(pUbicacion == null) return false;

            if (pUbicacion.sucursal == null)
            {
                throw new Exception("Debe ingresar una sucursal válida.");
            }

            if (pUbicacion.vehiculo == null)
            {
                throw new Exception("Debe ingresar un vehículo válido.");
            }

            if (pUbicacion.Cantidad <= 0)
            {
                throw new Exception("Debe ingresar una cantidad mayor a 0.");
            }

            Sucursal[] listaSucursales = DataAcces.ListarSucursales();

            bool sucursalEncontrada = false;

            for (int x = 0; x < DataAcces.CantidadSucursales(); x++)
            {
                if (pUbicacion.sucursal.IdSucursal== listaSucursales[x].IdSucursal)
                {
                    sucursalEncontrada = true;
                    break;
                }
            }
            if (sucursalEncontrada == false)
            {
                throw new Exception("Debe ingresar una sucursal registrada.");
            }


            Vehiculo[] listaVehiculos = DataAcces.ListarVehiculos();

            bool vehiculoEncontrado = false;

            for (int x = 0; x < DataAcces.CantidadVehiculos(); x++)
            {
                if (pUbicacion.vehiculo.IdVehiculo == listaVehiculos[x].IdVehiculo)
                {
                    vehiculoEncontrado = true;
                    break;
                }
            }
            if (vehiculoEncontrado == false)
            {
                throw new Exception("Debe ingresar un vehículo registrado.");
            }

            if (pUbicacion.sucursal.EstadoSucursal == false)
            {
                throw new Exception("Debe seleccionar una sucursal activa.");
            }

            VehiculoXSucursal[] listaUbicaciones = DataAcces.ListarUbicaciones();

            for (int i = 0; i < DataAcces.CantidadUbicaciones(); i++)
            {
                if ( pUbicacion.vehiculo.IdVehiculo == listaUbicaciones[i].vehiculo.IdVehiculo && pUbicacion.sucursal.IdSucursal == listaUbicaciones[i].sucursal.IdSucursal)
                {
                    listaUbicaciones[i].Cantidad += pUbicacion.Cantidad;
                    return true;
                }
            }

            if (DataAcces.CantidadUbicaciones() == listaUbicaciones.Length)
            {
                throw new Exception("La base de datos de registro de vehículos por sucursal, está llena.");
            }

            return DataAcces.AgregarUbicacion(pUbicacion);
        }

        public VehiculoXSucursal[] ListarUbicaciones()
        {
            return DataAcces.ListarUbicaciones();
        }

    }
}
