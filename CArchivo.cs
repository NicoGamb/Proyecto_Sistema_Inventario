using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Proyecto_Inventario
{
    class CArchivo
    {
        private string ruta;

        public CArchivo (string ruta)
        {
            this.ruta = ruta;
        }

        public void Guardar(List<CProducto> productos)
        {
            using (StreamWriter sw = new StreamWriter(ruta, false))
            {
                foreach(var p in productos) 
                    {
                        sw.WriteLine($"{p.Codigo};{p.Nombre};{p.Categoria};{p.Stock};{p.PrecioUnidad}");
                    }
            }
        }

        public List<CProducto> Cargar()
        {
            List<CProducto> productos = new List<CProducto>();

            if (File.Exists(ruta))
            {
                using (StreamReader sr = new StreamReader(ruta))
                { 
                    string linea;
                    while ((linea = sr.ReadLine()) != null)
                    {
                        string[] datos = linea.Split(';');
                        if (datos.Length == 5)
                        {
                            string codigo = datos[0];
                            string nombre = datos[1];
                            string categoria = datos[2];
                            ushort stock = ushort.Parse(datos[3]);
                            float precioUnidad = float.Parse(datos[4]);

                            productos.Add(new CProducto(codigo, nombre, categoria, stock, precioUnidad));
                        }
                    }
                }
            }
            return productos;
        }
    }
}
