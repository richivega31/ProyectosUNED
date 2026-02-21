using Proyecto.AccesoDatos;
using Proyecto.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto.Negocio
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE CATEGORIA LÓGICA DE NEGOCIO
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// En esta clase se encuentra la lógica de negocio para el manejo de las categorías de vehículos, como agregar una categoría con 
    /// las validaciones de llenado obligatorio de los campos Nombre y Descripción. Además, se valida que no existan dos categorías con 
    /// el mismo nombre y que la base de datos no esté llena. Por último, se incluyó un método que devuelve la lista de las categorías de los vehícuos. 
    /// </summary>
    public class CategoriaN
    {

        public bool AgregarCategoria (CategoriaVehiculo pCategoria)
        {

            if ( pCategoria == null ) return false;

            if (string.IsNullOrEmpty(pCategoria.NombreCategoria))
            {
                throw new Exception("Debe colocar el nombre de la categoría.");
            }

            if (string.IsNullOrEmpty(pCategoria.Descripcion))
            {
                throw new Exception("Debe colocar una descripción de la categoría.");
            }

            CategoriaVehiculo[] listaCategoria = DataAcces.ListarCategorias();

            for (int i = 0; i < DataAcces.CantidadCategoria(); i++)
            {
                if (listaCategoria[i].NombreCategoria.ToUpper() == pCategoria.NombreCategoria.ToUpper())
                {
                    throw new Exception("La categoría ya existe. ");
                }
            }

            if (DataAcces.CantidadCategoria() == listaCategoria.Length)
            {
                throw new Exception("La base de datos de categoría de vehículos, está llena.");
            }

            return DataAcces.AgregarCategoria (pCategoria);
        }

        public int CantidadCategorias()
        {
            return DataAcces.CantidadCategoria();
        }

        public CategoriaVehiculo[] ListarCategorias()
        {
            return DataAcces.ListarCategorias();
        }

    }
}
