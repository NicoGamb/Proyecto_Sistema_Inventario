using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Inventario
{
    class CEjecutable
    {
        static void Main()
        {
            ushort opcion1;
            string opcion2;
            bool valido;
            bool salir = false;
            CInventario inventario = new CInventario("productos.txt");
            
            do
            {
                Console.Clear();
                Console.WriteLine("\n\n\t\t\t\t-----------GESTION DE INVENTARIO-----------");
                Console.WriteLine("\n\n\t\t\t\t1: Añadir nuevo producto.");
                Console.WriteLine("\n\t\t\t\t2: Editar.");
                Console.WriteLine("\n\t\t\t\t3: Eliminar producto.");
                Console.WriteLine("\n\t\t\t\t4: Buscar producto.");
                Console.WriteLine("\n\t\t\t\t5: Ver lista de productos.");
                Console.WriteLine("\n\t\t\t\t6: Ver producto mas caro.");
                Console.WriteLine("\n\t\t\t\t7: Ver productos con stock mas bajo.");
                Console.WriteLine("\n\t\t\t\t8: Ver precio total del inventario.");
                Console.WriteLine("\n\t\t\t\t0: Salir.");

                Console.Write("\n\n\t\t\t\tSeleccione una opcion: ");
                opcion2 = Console.ReadLine();

                valido = ushort.TryParse(opcion2, out opcion1);

                Console.Clear();

                if (!valido || opcion1 > 8)
                {
                    Console.WriteLine("\n\n\t---Opcion inválida---");
                    Console.Write("\n\tPresione cualquier tecla para volver al menu");
                    Console.ReadKey();
                    continue;
                }
                else
                {
                    switch(opcion1)
                    {
                        case 1:
                            inventario.NuevoProducto();
                            break;

                        case 2:
                            Console.Write("\n\n\n\tIngrese codigo de producto: ");
                            string codigo = Console.ReadLine();
                            inventario.Modificar(codigo);
                            break;

                        case 3:
                            Console.Write("\n\n\n\tIngrese codigo de producto: ");
                            codigo = Console.ReadLine();
                            inventario.EliminarProducto(codigo);
                            break;
                       
                        case 4:
                            Console.Write("\n\n\n\tIngrese codigo de producto: ");
                            codigo = Console.ReadLine();
                            var encontrado = inventario.BuscarProducto(codigo);
                            if (encontrado != null)
                            {
                                Console.WriteLine(encontrado.DarDatos());
                            }
                            else
                            {
                                Console.WriteLine("\n\n\n\tCodigo no encontrado.");
                            }
                                break;
                       
                        case 5:
                            Console.WriteLine("\n\n\n\tLista de productos: ");
                            inventario.ListarProductos();
                            break;
                       
                        case 6:
                            var masCaro = inventario.ProductoMasCaro();
                            if (masCaro != null)
                            {
                                Console.Write("\n\n\n\tProducto mas caro: ");
                                Console.WriteLine(masCaro.DarDatos());
                            }else
                            {
                                Console.WriteLine("\n\n\n\tNo hay productos cargados.");
                            }
                                break;
                        
                        case 7:
                            Console.Write("\n\n\n\tIngrese umbral de stock: ");
                            int umbral = int.Parse(Console.ReadLine());
                            inventario.ProductoBajoStock(umbral);
                            break;
                       
                        case 8:
                            Console.WriteLine("\n\n\tValor total de inventario: $" + inventario.ValorTotal().ToString());
                            break;

                        case 0:
                            salir = true;
                            Console.WriteLine("\n\n\tSaliendo del sistema...");
                            break;

                        default:
                            Console.WriteLine("\n\n\n\t---Opción inválida---");
                            break;

                    }

                   

                    Console.Write("\n\tPresione cualquier tecla para continuar");
                    Console.ReadKey();

                    
                }

            } while (!salir);




        }
    }
}
