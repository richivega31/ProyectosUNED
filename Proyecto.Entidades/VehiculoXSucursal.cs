using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto.Entidades
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE VEHÍCULOXSUCURSAL
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// Esta clase representa la asociación entre vehículos y sucursales. Contiene unicamente los atributos de sucursal, 
    /// vehículo y cantidad. El atributo sucursal es una referencia a un objeto Sucursal previamente almacenado, que representa 
    /// la sucursal a la que se le asigna el vehículo. El atributo vehículo es una referencia a un objeto Vehiculo previamente almacenado. 
    /// El atributo cantidad representa la cantidad de vehículos de ese modelo específico que se asignan a esa sucursal. 
    /// </summary>
    public class VehiculoXSucursal
    {

        public Sucursal sucursal {  get; set; }//Vehículo por sucursal, tiene una sucursal


        public Vehiculo vehiculo { get; set; } //Vehículo por sucursal, tiene vehículos

        public int Cantidad { get; set; } //Vehículo por sucursal, tiene cantidad de vehículos, pero esto es un atributo propio.

    }
}
