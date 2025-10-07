using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Inventario
{
    class CInventario
    {
        private List<CProducto> Productos;
        private CArchivo Archivo;

        public CInventario(string ruta)
        {
            Archivo = new CArchivo(ruta);
            Productos = Archivo.Cargar();
        }

        public void Guardar()
        {
            Archivo.Guardar(Productos);
        }

        string codigo;
        string nombre;
        string categoria;
        ushort stock;
        float precioUnidad;

        public void NuevoProducto()
        {
            Console.Write("\n\n\n\tIngrese codigo del nuevo producto: ");
            codigo = Console.ReadLine();

            if (BuscarProducto(codigo) == null)
            {
                Console.Write("\n\tNombre y peso (kg,g,L,ml,etc): ");
                nombre = Console.ReadLine();

                Console.Write("\n\tCategoria: ");
                categoria = Console.ReadLine();

                Console.Write("\n\tStock disponible: ");
                stock = ushort.Parse(Console.ReadLine());

                Console.Write("\n\tPrecio por unidad: $");
                precioUnidad = float.Parse(Console.ReadLine());

                CProducto nuevo = new CProducto(codigo, nombre, categoria, stock, precioUnidad);
                Productos.Add(nuevo);
                Guardar();
                Console.WriteLine("\n\t---Producto añadido correctamente---");
            }
            else
            {
                Console.WriteLine("\n\t---El codigo de producto ya existe---");
            }
        }

        public void ListarProductos()
        {
            if (Productos.Count == 0)
            {
                Console.WriteLine("\n\n\n\t---No se cargo ningun producto---");
                return;
            }
            else
            {
                foreach (CProducto p in Productos)
                {
                    Console.WriteLine(p.DarDatos());
                }
            }
        }

        public CProducto BuscarProducto(string codigo)
        {
            foreach (CProducto p in Productos)
            {
                if (p.Codigo == codigo)
                {
                    return p;
                } 
            }

            return null;

        }
    
        public void Modificar (string codigo)
        {
            CProducto p = BuscarProducto(codigo);
            if (p == null)
            {
                Console.WriteLine("\n\t---Producto no encontrado---");
                return;
            }
            else
            {
                Console.WriteLine(p.DarDatos());
                Console.Write("\n\tIngrese nuevo stock disponible: ");
                p.Stock = ushort.Parse(Console.ReadLine());

                Console.Write("\n\tIngrese nuevo precio: $");
                p.PrecioUnidad = float.Parse(Console.ReadLine());
                Guardar();
                Console.Write("\n\t---Producto modificado correcatamente---");
            }
        }
    
        public void EliminarProducto(string codigo)
        {
            CProducto p = BuscarProducto(codigo);
            if(p == null)
            {
                Console.WriteLine("\n\t---Producto no encontrado---");
                return;
            }
            else
            {
                Productos.Remove(p);
                Guardar();
                Console.WriteLine("\n\t---Producto eliminado correctamente---");
            }
        }

        public CProducto ProductoMasCaro()
        {
            if(Productos.Count == 0)
            {
                return null;
            }

            CProducto masCaro = Productos[0];
            foreach (CProducto p in Productos)
            {
                if(p.PrecioUnidad > masCaro.PrecioUnidad)
                {
                    masCaro = p;
                }
            }
            return masCaro;
        }

        public void ProductoBajoStock(int umbral)
        {
            bool bajoStock = false;
            foreach (CProducto p in Productos)
            {
                if (p.Stock <= umbral)
                {
                    Console.WriteLine(p.DarDatos());
                    bajoStock = true;
                }
            }
            if (!bajoStock)
            {
                Console.WriteLine("\n\t---No hay productos con stock por debajo del umbral---");
            }

        }

        public double ValorTotal()
        {
            double total = 0;
            foreach (CProducto p in Productos)
            {
                total += p.DarValorTotal();
            }
            return total;
        }
    }
}