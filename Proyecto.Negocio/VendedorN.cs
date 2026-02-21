using Proyecto.AccesoDatos;
using Proyecto.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto.Negocio
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE VENDEDOR LÓGICA DE NEGOCIO
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// En esta clase se encuentra la lógica de negocio para el manejo de vendedores, como el método para agregar un vendedor con las 
    /// validaciones de llenado obligatorio del NombreCompleto, Telefono y la validación que impide ingresos duplicados de vendedores. 
    /// También se valida que la base de datos de vendedores no se encuentre llena. Por último, se incluyó un método que devuelve 
    /// la lista de los vendedores registrados.
    /// </summary>
    public class VendedorN
    {

        public bool Agregar (Vendedor pVendedor)
        {
            if (pVendedor == null) return false;    

            if (string.IsNullOrEmpty(pVendedor.NombreCompleto))
            {
                throw new Exception("El nombre del vendedor está vacío");
            }
            if (string.IsNullOrEmpty(pVendedor.Telefono))
            {
                throw new Exception("Debe ingresar un numero de telefono para el vendedor.");
            }

            Vendedor[] listaVendedores = DataAcces.ListarVendedores();

            for (int i = 0; i < DataAcces.CantidadVendedores(); i++)
            {
                if (listaVendedores[i].Identificacion == pVendedor.Identificacion)
                {
                    throw new Exception("El vendedor ya existe. ");
                }
            }

            if (DataAcces.CantidadVendedores() == listaVendedores.Length)
            {
                throw new Exception("La base de datos de vendedores, está llena.");
            }

            return DataAcces.AgregarVendedor(pVendedor);
        }

        public Vendedor[] ListarVendedores()
        {
            return DataAcces.ListarVendedores();
        }
    }
}
