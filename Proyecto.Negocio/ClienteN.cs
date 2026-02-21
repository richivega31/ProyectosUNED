using Proyecto.AccesoDatos;
using Proyecto.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto.Negocio
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE CLIENTE LÓGICA DE NEGOCIO
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// Esta clase almacena la lógica de negocio para el manejo de los clientes, como agregar un cliente con las validaciones de 
    /// llenado obligatorio de los campos NombreCompleto e Identificación. Además, valida que no exista dos veces el mismo cliente con la misma identificación 
    /// y que la base de datos no esté llena. Por último, se incluyó un método que devuelve la lista de los clientes registrados.
    /// </summary>
    public class ClienteN
    {

        public bool Agregar(Cliente pCliente)
        {
            
            if (pCliente == null) return false;

            if (string.IsNullOrEmpty(pCliente.NombreCompleto))
            {
                throw new Exception("El nombre del cliente está vacío.");
            }
            if (string.IsNullOrEmpty(pCliente.Identificacion))
            {
                throw new Exception("La identificación del cliente está vacía.");
            }

            Cliente[] listaClientes = DataAcces.ListarClientes();

            for (int i = 0; i < DataAcces.CantidadClientes(); i++)
            {
                if (listaClientes[i].Identificacion == pCliente.Identificacion)
                {
                    throw new Exception("El cliente ya existe. ");
                }
            }

            if (DataAcces.CantidadClientes() == listaClientes.Length)
            {
                throw new Exception("La base de datos de cliente, está llena.");
            }
            
            return DataAcces.AgregarCliente(pCliente);
        }

        public Cliente[] ListarClientes()
        {
            return DataAcces.ListarClientes();
        }

    }
}
