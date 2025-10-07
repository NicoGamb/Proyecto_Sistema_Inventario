using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Inventario
{
    class CProducto
    {
        private string codigo;
        private string nombre;
        private string categoria;
        private ushort stock;
        private float precioUnidad;
        
        public string Codigo
        {
            get { return codigo; }
        }

        public string Nombre
        {
            get { return nombre; }
        }

        public string Categoria
        {
            get { return categoria; }
        }

        public ushort Stock
        {
            get { return stock; }
            set { stock = value; }
        }

        public float PrecioUnidad
        {
           get { return precioUnidad; }
           set { precioUnidad = value; }
        }


        public CProducto (string codigo, string nombre, string categoria, ushort stock, float precioUnidad)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            this.categoria = categoria;
            this.stock = stock;
            this.precioUnidad = precioUnidad;
        }

        public float DarValorTotal()
        {
            
                float total = stock * precioUnidad;
                return total;
            
        }
        public string DarDatos()
        {
            string texto = "\n\n\tCODIGO: " + codigo + "\n\tNOMBRE: " + nombre + "\n\tCATEGORIA: " + categoria + "\n\tSTOCK DISPONIBLE: " + stock + "\n\tPRECIO X UNIDAD: $" + precioUnidad + "\n\tVALOR TOTAL DE STOCK: $" + DarValorTotal();
            return texto;        
        }


    }
}
