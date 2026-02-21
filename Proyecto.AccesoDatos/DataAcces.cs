using System;
using System.Collections.Generic;
using System.Text;
using Proyecto.Entidades;

namespace Proyecto.AccesoDatos
{
    /* UNED I CUATRIMESTRE 
 * PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE DataAccess
 * ESTUDIANTE: RICARDO VEGA ALFARO
 * FECHA:14/02/2026
 * 
 */

    /// <summary>
    /// En esta capa se crean los métodos estáticos para agregar, listar y contar los objetos de cada clase.
    /// Además, se declaran los arreglos estáticos para almacenar los objetos de cada clase.
    /// </summary>
    /// <remarks>Esta clase funciona como almacenamiento de los datos de cada uno de las clases de Entidades, 
    /// almacenando la información en arreglos de tamaños fijos, utilizando contadores de objetos y devolviendo
    /// las listas de cada una de las entidades.</remarks>
    public class DataAcces
    {
        private static int contadorCliente = 0;
        private static int contadorVendedor = 0;
        private static int contadorCategoria = 0;
        private static int contadorVehiculo = 0;
        private static int contadorSucursal = 0;
        private static int contadorUbicion = 0;

        public static Cliente[] ArregloClientes = new Cliente[5];

        public static Vendedor[] ArregloVendedor = new Vendedor[20];

        public static CategoriaVehiculo[] ArregloCategoria = new CategoriaVehiculo[20];

        public static Vehiculo[] ArregloVehiculos = new Vehiculo[50];

        public static Sucursal[] ArregloSucursales = new Sucursal[5];

        public static VehiculoXSucursal[] ArregloUbicacionVehiculos = new VehiculoXSucursal[100];


        public static bool AgregarCliente(Cliente pCliente)
        {
            ArregloClientes[contadorCliente] = pCliente;
            contadorCliente++;

            return true;
        }

        public static Cliente[] ListarClientes()
        {
            return ArregloClientes;
        }

        public static int CantidadClientes()
        {
            return contadorCliente;
        }

        public static bool AgregarVendedor(Vendedor pVendedor)
        {
            ArregloVendedor[contadorVendedor] = pVendedor;
            contadorVendedor++;
            return true;
        }

        public static Vendedor[] ListarVendedores()
        {
            return ArregloVendedor; 
        }

        public static int CantidadVendedores()
        {
            return contadorVendedor;
        }


        public static bool AgregarCategoria(CategoriaVehiculo pCategoriaVehiculo)
        {
            ArregloCategoria[contadorCategoria] = pCategoriaVehiculo;
            contadorCategoria++;
            return true;
        }

        public static CategoriaVehiculo[] ListarCategorias()
        {
            return ArregloCategoria;
        }

        public static int CantidadCategoria()
        {
            return contadorCategoria;
        }

        public static bool AgregarVehiculo(Vehiculo pVehiculo)
        {
            ArregloVehiculos[contadorVehiculo] = pVehiculo;
            contadorVehiculo++;
            return true;
        }

        public static Vehiculo[] ListarVehiculos()
        {
            return ArregloVehiculos;
        }

        public static int CantidadVehiculos()
        {
            return contadorVehiculo;
        }

        public static bool AgregarSucursal(Sucursal pSucursal)
        {
            ArregloSucursales[contadorSucursal] = pSucursal;
            contadorSucursal++;
            return true;
        }

        public static Sucursal[] ListarSucursales()
        {
            return ArregloSucursales;
        }

        public static int CantidadSucursales()
        {
            return contadorSucursal;
        }

        public static bool AgregarUbicacion (VehiculoXSucursal pUbicacion)
        {
            ArregloUbicacionVehiculos[contadorUbicion] = pUbicacion;
            contadorUbicion++;

            return true;
        }
        public static VehiculoXSucursal[] ListarUbicaciones()
        {
            return ArregloUbicacionVehiculos;
        }

        public static int CantidadUbicaciones()
        {
            return contadorUbicion;
        }

    }
}
