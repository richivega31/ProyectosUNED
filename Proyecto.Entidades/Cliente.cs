using System;
using System.Collections.Generic;
using System.Text;

/* UNED I CUATRIMESTRE 
 * PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE CLIENTE
 * ESTUDIANTE: RICARDO VEGA ALFARO
 * FECHA:14/02/2026
 * 
 */

namespace Proyecto.Entidades
{/* UNED I CUATRIMESTRE 
 * PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, CLASE CLIENTE
 * ESTUDIANTE: RICARDO VEGA ALFARO
 * FECHA:14/02/2026
 * 
 */
    /// <summary>
    /// Esta clase representa a un cliente en el programa. Hereda de la clase Persona, lo que significa 
    /// que un cliente es una persona con atributos adicionales específicos para su rol como cliente.
    /// Por esto se definen solo los atributos adicionales como IdCliente, FechaRegistro y EstadoCliente.
    /// </summary>
    public class Cliente : Persona 
    {

        public int IdCliente { get; set; }

        public DateOnly FechaRegistro { get; set; }

        public bool EstadoCliente { get; set; }



    }
}
