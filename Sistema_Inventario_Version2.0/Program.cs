using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


namespace Sistema_Inventario_Version2
{
    
    class Program
    {
        
        static void Main(string[] args)
        {

            int opcion = 0;
            string contraseñaGuardada = "", contraseñaIngresada = "";

            List<Producto> productos_Lista = new List<Producto>();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Por favor registre una nueva contraseña: ");
            Console.ResetColor();

            do
            {
                contraseñaGuardada = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(contraseñaGuardada))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("La contraseña no puede estar vacía. Inténtelo nuevamente.");
                    Console.ResetColor();
                    Console.Write("...");
                }
                else
                    break;
            } while (true);

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Contraseña registrada exitosamente.");
            Console.ResetColor();
            Console.WriteLine("");


            Console.WriteLine("Por favor, ingrese la contraseña para acceder al sistema: ");

            do
            {
                contraseñaIngresada = Console.ReadLine();
                if (contraseñaIngresada != contraseñaGuardada)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Contraseña incorrecta. Inténtelo nuevamente.");
                    Console.ResetColor();
                    Console.Write("...");
                }
                else
                    break;
            } while (true);

            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Acceso concedido.");
            Console.ResetColor();
            Console.WriteLine("");


            Console.WriteLine("Bienvenido al sistema de Control de Inventario Versión 2.0.");
            Console.WriteLine("A continuación usted verá las opciones disponibles.");
            Console.WriteLine("");
            do
            {
                Console.WriteLine("==== MENÚ DE OPCIONES ====");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Ver lista de productos");
                Console.WriteLine("3. Buscar producto");
                Console.WriteLine("4. Eliminar producto");
                Console.WriteLine("5. Generar reporte de stock");
                Console.WriteLine("6. Salir");
                Console.WriteLine("============================");
                Console.WriteLine("");
                Console.Write("Seleccione una opción: ");
                opcion = int.TryParse(Console.ReadLine(), out opcion) ? opcion : 0;
                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("==== AGREGAR PRODUCTO ====");
                        Console.WriteLine("");

                        // NOMBRE DEL PRODUCTO
                        Console.WriteLine("Por favor, ingrese el nombre del producto: ");
                        string producto_nombre = Console.ReadLine();
                        while (string.IsNullOrWhiteSpace(producto_nombre) || producto_nombre.Length < 2)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("El nombre del producto no puede estar vacío y debe tener al menos 2 caracteres. Inténtelo nuevamente.");
                            Console.ResetColor();
                            Console.Write("...");
                            producto_nombre = Console.ReadLine();
                        }

                        // PRECIO DEL PRODUCTO
                        Console.WriteLine("");
                        Console.WriteLine("Por favor, ingrese el precio del producto: ");
                        Console.Write("$: ");
                        double producto_precio = double.TryParse(Console.ReadLine(), out producto_precio) ? producto_precio : 0;
                        while (producto_precio <= 50)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("El precio del producto no es válido. Inténtelo nuevamente.");
                            Console.ResetColor();
                            Console.Write("...");
                            producto_precio = double.TryParse(Console.ReadLine(), out producto_precio) ? producto_precio : 0;
                        }

                        // CANTIDAD DEL PRODUCTO
                        Console.WriteLine("");
                        Console.WriteLine("Por favor, ingrese la cantidad del producto: ");
                        int cantidad_producto = int.TryParse(Console.ReadLine(), out cantidad_producto) ? cantidad_producto : 0;
                        while (cantidad_producto < 0 || cantidad_producto == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("La cantidad del producto no es válido. Inténtelo nuevamente.");
                            Console.ResetColor();
                            Console.Write("...");
                            cantidad_producto = int.TryParse(Console.ReadLine(), out cantidad_producto) ? cantidad_producto : 0;
                        }

                        productos_Lista.Add(new Producto(producto_nombre, producto_precio, cantidad_producto));

                        Console.Clear();
                        Console.WriteLine("");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Producto agregado exitosamente.");
                        Console.ResetColor();
                        Console.WriteLine("Presiona enter para continuar...");
                        Console.ReadLine();

                        break;

                    case 2:
                        Console.WriteLine("==== VER LISTA DE PRODUCTOS ====");

                        if (productos_Lista.Count == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("No hay productos en la lista.");
                            Console.ResetColor();
                            Console.WriteLine("");
                        }
                        else
                        {
                            foreach (var p in productos_Lista)
                            {
                                p.MostrarInformacion();
                            }
                            Console.WriteLine("");
                        }

                        Console.WriteLine("Presiona enter para continuar...");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case 3:
                        Console.WriteLine("==== BUSCAR PRODUCTO ====");
                        Console.WriteLine("Por favor escribe el código del producto que deseas buscar: ");
                        int codigoBusqueda = int.TryParse(Console.ReadLine(), out codigoBusqueda) ? codigoBusqueda : 0;

                        var codigo_Encontrado = productos_Lista.Find(c => c.Codigo == codigoBusqueda);

                        if (codigo_Encontrado != null)
                        {
                            Console.WriteLine("");
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            codigo_Encontrado.MostrarInformacion();
                            Console.WriteLine("");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Producto no encontrado.");
                            Console.ResetColor();
                            Console.WriteLine("");
                        }

                        Console.ResetColor();
                        Console.WriteLine("Presiona enter para continuar...");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case 4:
                        Console.WriteLine("==== ELIMINAR PRODUCTO ====");
                        Console.WriteLine("Por favor, ingrese el código del producto que desea eliminar: ");
                        int codigoEliminar = int.TryParse(Console.ReadLine(), out codigoEliminar) ? codigoEliminar : 0;

                        if (codigoEliminar <= 0 || codigoEliminar == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("El código ingresado no es válido. Inténtelo nuevamente.");
                            Console.ResetColor();
                            Console.Write("...");
                            codigoEliminar = int.TryParse(Console.ReadLine(), out codigoEliminar) ? codigoEliminar : 0;
                        }

                        var codigo_AEliminar = productos_Lista.Find(c => c.Codigo == codigoEliminar);

                        if (codigo_AEliminar != null)
                        {
                            Console.WriteLine("");
                            Console.ForegroundColor = ConsoleColor.Green;
                            productos_Lista.Remove(codigo_AEliminar);
                            Console.WriteLine("Producto eliminado exitosamente.");
                            Console.ResetColor();
                            Console.WriteLine("");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Producto no encontrado.");
                            Console.ResetColor();
                            Console.WriteLine("");
                        }

                        Console.WriteLine("Presiona enter para continuar...");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case 5:

                        int bajo_Stock = 0;

                        Console.WriteLine("==== GENERAR INFORME DE STOCK ====");
                        foreach (var p in productos_Lista)
                        {
                            if (p.Cantidad < 5)
                            {
                                bajo_Stock++;
                            }
                        }

                        Producto[] Stock = new Producto[bajo_Stock];

                        if (Stock.Length == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("No hay productos con bajo stock.");
                            Console.ResetColor();
                            Console.WriteLine("");
                            break;
                        }

                        int i_Array = 0;

                        foreach (var p in productos_Lista)
                        {
                            if (p.Cantidad < 5)

                            {
                                Stock[i_Array++] = p;
                            }
                        }

                        foreach (var p in Stock)
                        {
                            Console.WriteLine("");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("¡ ADVERTENCIA ! Productos con bajo stock:");
                            p.MostrarInformacion();
                            Console.ResetColor();
                            Console.WriteLine("");
                            
                        }

                        Console.WriteLine("Presiona enter para continuar...");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                }
            }
            while (opcion != 6);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Saliendo del programa...");
            Console.WriteLine("");
            Console.WriteLine("Gracias por usar el programa. Hasta luego!");
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadLine();

        }
    }

    class Producto
    {
        private int codigo { get; set; }
        private string nombre { get; set; }
        private double precio { get; set; }
        private int cantidad { get; set; }

        private static int contador = 1000;


        public Producto(string nombre, double precio, int cantidad)
        {
            this.codigo = contador++;
            this.nombre = nombre;
            this.precio = precio;
            this.cantidad = cantidad;
        }

        public int Codigo => codigo;

        public int Cantidad => cantidad;


        public void MostrarInformacion()
        {
            Console.WriteLine("==========================");
            Console.WriteLine("Código: {0}", codigo);
            Console.WriteLine("Nombre: {0}", nombre);
            Console.WriteLine("Precio: $ {0}", precio);
            Console.WriteLine("Cantidad: {0}", cantidad);
            Console.WriteLine("===========================");
        }

    }
}

