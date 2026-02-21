using Proyecto.AccesoDatos;
using Proyecto.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto.Negocio
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE SUCURSAL LÓGICA DE NEGOCIO
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/

    /// <summary>
    /// En esta clase se encuentra la lógica de negocio para el manejo de las sucursales, como agregar una sucursal con las calidaciones
    /// de llenado obligatorio de los campos NombreSucursal. Dirección, Teléfono y Vendedor. Además valida que el vendedor ingresado realmente esté en la base de datos, 
    /// que no exista dos veces la misma sucursal y que la base de datos no esté llena. Por último, se incluyó un método que devuelve la lista de las sucursales registradas.
    /// </summary>
    public class SucursalesN
    {

        public bool AgregarSucursal (Sucursal pSucursal)
        {
            
            if (pSucursal == null) return false;

            if (string.IsNullOrEmpty(pSucursal.NombreSucursal))
            {
                throw new Exception("Debe ingresar el nombre de la sucursal.");
            }

            if (string.IsNullOrEmpty(pSucursal.Direccion))
            {
                throw new Exception("Debe ingresar una dirección para la sucursal.");
            }

            if (string.IsNullOrEmpty(pSucursal.Telefono))
            {
                throw new Exception("Debe ingresar un numero de telefono para la sucursal.");
            }

            if (pSucursal.vendedor == null)
            {
                throw new Exception("Debe ingresar un vendedor válido para la sucursal.");
            }

            Vendedor[] listaVendedores = DataAcces.ListarVendedores();

            bool encontrado = false;

            for (int x = 0; x < DataAcces.CantidadVendedores(); x++)
            {
                if (pSucursal.vendedor.IdVendedor == listaVendedores[x].IdVendedor)
                {
                    encontrado = true;
                    break;
                }
            }
            if (encontrado == false)
            {
                throw new Exception("Debe ingresar un vendedor registrado para la sucursal.");
            }

                Sucursal[] listaSucursales = DataAcces.ListarSucursales();

            for (int i = 0; i < DataAcces.CantidadSucursales(); i++)
            {
                if (listaSucursales[i].NombreSucursal == pSucursal.NombreSucursal) 
                {
                    throw new Exception("Esta sucursal ya existe.");
                }
            }

            if (DataAcces.CantidadSucursales() == listaSucursales.Length)
            {
                throw new Exception("La base de datos de sucursales, está llena.");
            }

            return DataAcces.AgregarSucursal(pSucursal);
        }

        public int CantidadSucursales()
        {
            return DataAcces.CantidadSucursales();
        }

        public Sucursal[] ListarSucursales()
        {
            return DataAcces.ListarSucursales();
        }

    }
}
