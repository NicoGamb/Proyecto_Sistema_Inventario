-- Sistema de Inventario en C#

Proyecto desarrollado en C# (.NET) como aplicación de consola.
Permite gestionar productos de un inventario mediante un menú simple e intuitivo, aplicando los principios básicos de la programación orientada a objetos.

-- Funcionalidades

* Agregar nuevos productos con código, nombre, categoría, stock y precio.
* Modificar o eliminar productos existentes.
* Buscar productos por su código.
* Listar todos los productos registrados.
* Calcular el valor total del inventario.
* Mostrar los productos con stock bajo.
* Indicar cuál es el producto más caro.

-- Estructura del proyecto

El código está dividido en clases para mantener una buena organización:

* CProducto.cs: define los datos y métodos de cada producto.
* CInventario.cs: gestiona la lista de productos y las operaciones principales.
* CArchivo.cs: maneja la lectura y escritura en el archivo de texto.
* CEjecutable.cs: contiene el menú principal y la interacción con el usuario.

-- Almacenamiento

Los productos se guardan en un archivo llamado productos.txt, en formato de texto delimitado por comas.
Esto permite mantener los datos entre ejecuciones sin necesidad de una base de datos.

-- Conceptos aplicados

* Programación Orientada a Objetos (POO).
* Encapsulamiento y uso de propiedades.
* Colecciones genéricas (`List<T>`).
* Lectura y escritura de archivos.
* Validación de datos de entrada.

-- Próximas mejoras

La estructura del programa permite seguir ampliándolo.
En el futuro podría incluir:

* Interfaz gráfica con Windows Forms o WPF.
* Conexión a SQL Server.
* Reportes automáticos de stock y precios.
* Exportación de datos a CSV o PDF.

-- Autor
  
Nicolás Gambino.

Estudiante de la Tecnicatura Universitaria en Programación
Universidad Nacional del Oeste – Buenos Aires, Argentina
