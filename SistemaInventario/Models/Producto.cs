using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SistemaInventario.Models
{
    public class Producto
    {

        private int idProducto;
        private string nombreProducto;
        private decimal precioProducto;
        private int cantidadProducto;
        private string descripcionProducto;


        public int IdProducto
        {
            get { return idProducto; }
            set { idProducto = value; }
        }

        public string NombreProducto
        {
            get { return nombreProducto; }
            set { nombreProducto = value; }
        }

        public decimal PrecioProducto
        {
            get { return precioProducto; }
            set { precioProducto = value; }
        }

        public int CantidadProducto
        {
            get { return cantidadProducto; }
            set { cantidadProducto = value; }
        }

        public string DescripcionProducto
        {
            get { return descripcionProducto; }
            set { descripcionProducto = value; }
        }

        public Producto()
        {
        }


        public Producto(int idProducto, string nombreProducto, decimal precioProducto, int cantidadProducto, string descripcionProducto)
        {
            this.idProducto = idProducto;
            this.nombreProducto = nombreProducto;
            this.precioProducto = precioProducto;
            this.cantidadProducto = cantidadProducto;
            this.descripcionProducto = descripcionProducto;
        }


        public override string ToString()
        {
            return $"ID: {idProducto} | Nombre: {nombreProducto} | Precio: {precioProducto:C} | Stock: {cantidadProducto}";
        }
    }
}