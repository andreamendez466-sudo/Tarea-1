using System;

class GimnasioSolidarista
{
    // Este vector tiene 5 elementos, y cada uno representa un tipo de membresía que ofrece el gimnasio.
    static string[] membresias = { "Mensual", "Trimestral", "Anual", "Premium", "Estudiantil" };

    // Matriz de transacciones: fila x 3 columnas (índice membresía, monto, estado)
    static int[,] transacciones = new int[10, 3]; // Máximo 10 transacciones
    static int contadorTransacciones = 0;

    static void Main()
    {
        int opcion;

        do                          // menu principal
        {
            Console.Clear();
            Console.WriteLine("***Bienvenidos al Gimnasio Solidarista***");
            Console.WriteLine("1. Ver tipos de membresías");
            Console.WriteLine("2. Registrar membresía");
            Console.WriteLine("3. Ver transacciones");
            Console.WriteLine("4. Cambiar estado de la membresía");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)  // switch para las opciones del menu
            {
                case 1: MostrarMembresias(); break;
                case 2: RegistrarTransaccion(); break;
                case 3: VerTransacciones(); break;
                case 4: CambiarEstado(); break;
                case 0:
                    Console.WriteLine("\n*****Gracias por preferirnos GYMSOL****");
                    break;
                default:
                    Console.WriteLine("Opción inválida."); break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 0); // fin del do
    }

    static void MostrarMembresias()  // funcion para mostrar las membresias
    {
        Console.WriteLine("\n--- Tipos de membresías ---");
        for (int i = 0; i < membresias.Length; i++)
        {
            Console.WriteLine($"{i}. {membresias[i]}");
        }
    }

    static void RegistrarTransaccion() // funcion para registrar la transaccion
    {
        if (contadorTransacciones >= 10)
        {
            Console.WriteLine("Se ha alcanzado el límite de transacciones.");
            return;
        }

        MostrarMembresias();
        Console.Write("\nIngrese el tipo de membresía que desea adquirir: ");
        int indice = int.Parse(Console.ReadLine());

        if (indice < 0 || indice >= membresias.Length)
        {
            Console.WriteLine("Índice inválido.");
            return;
        }

        Console.Write("Digite la cantidad de membresias que desea (1memb p/persona): ");
        int cant = int.Parse(Console.ReadLine());

        transacciones[contadorTransacciones, 0] = indice;
        transacciones[contadorTransacciones, 1] = cant;
        transacciones[contadorTransacciones, 2] = 1; // Estado activo por defecto

        contadorTransacciones++;
        Console.WriteLine("Transacción registrada exitosamente.");
    }

    static void VerTransacciones() // funcion para ver las transacciones
    {
        Console.WriteLine("\n--- Resumen de tu membresia ---");
        for (int i = 0; i < contadorTransacciones; i++)
        {
            int indice = transacciones[i, 0];
            int cant = transacciones[i, 1];
            int estado = transacciones[i, 2];
            string estadoTexto = EstadoTexto(estado);

            Console.WriteLine($"{i}Membresía: {membresias[indice]}, Cantidad: {cant}, Estado: {estadoTexto} ");
        }
    }

    static void CambiarEstado()    // funcion para cambiar el estado de la membresia
    {
        VerTransacciones();
        Console.Write("\nDigite 0 para modificar su membresia: ");
        int trans = int.Parse(Console.ReadLine());

        if (trans < 0 || trans >= contadorTransacciones)
        {
            Console.WriteLine("Transacción no encontrada.");
            return;
        }

        Console.WriteLine("Estados disponibles: 0 = Activo, 1 = Inactivo, 2 = Finalizado");
        Console.Write("Nuevo estado: ");
        int nuevoEstado = int.Parse(Console.ReadLine());

        if (nuevoEstado < 0 || nuevoEstado > 2)
        {
            Console.WriteLine("Estado inválido.");
            return;
        }

        transacciones[trans, 2] = nuevoEstado;
        Console.WriteLine("Estado actualizado correctamente.");
    }

    static string EstadoTexto(int estado)
    {
        switch (estado)
        {
            case 0: return "Activo";
            case 1: return "Inactivo";
            case 2: return "finalizado";
            default: return "Desconocido";
        }
    }
}


//Una matriz o un vector creo que son suficientes en lugar de una lista 
//o una clase porque  el caso no requiere de una colección de datos mayor ni tampoco
//mucha memoria y rendimiento, es decir es un programa sencillo.