using System;
using System.Collections.Generic;
using System.Linq;
using System.Text; //me lo pidio para un ejercicio, aunque no recuerdo para cual xD

namespace EjerciciosColecciones
{
    class Program
    {
        // Instancia random compartida para los ejercicios que la necesiten
        private static Random rand = new Random();

        static void Main()
        {
            Title("Ejercicios de Colecciones - Clase 4");
            Console.WriteLine("¿Qué ejercicio quieres seleccionar?");

            string[] ejercicios =
            {
                "1 Promedio de 10 notas",
                "2 Conteo de mayores de edad",
                "3 Nombre más largo y corto",
                "4 Lista de supermercado interactiva",
                "5 Matriz 5x5 'P' e 'I'",
                "6 Matriz 5x7 de temperaturas",
                "7 Matriz con tablas de multiplicar",
                "8 Buscar la 'X' en la matriz",
                "9 Diccionario de calificaciones",
                "10 Simulador de cola en ventanilla",
                "11 Inventario con múltiples colecciones (Extra)",
                "Finalizar Proceso"
            };

            string? input = "";
            bool finishProcess = false;

            while (!finishProcess)
            {
                Console.WriteLine("\n" + new string('=', 40));
                for (int i = 0; i < ejercicios.Length; i++)
                {
                    // El menú ahora muestra índice + 1
                    Console.WriteLine($"{i + 1} - {ejercicios[i]}");
                }
                Console.WriteLine(new string('=', 40));

                Console.Write($"Ingresá un número (1-{ejercicios.Length}): ");
                input = Console.ReadLine();

                if (int.TryParse(input, out int opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            Ejercicio1();
                            break;
                        case 2:
                            Ejercicio2();
                            break;
                        case 3:
                            Ejercicio3();
                            break;
                        case 4:
                            Ejercicio4();
                            break;
                        case 5:
                            Ejercicio5();
                            break;
                        case 6:
                            Ejercicio6();
                            break;
                        case 7:
                            Ejercicio7();
                            break;
                        case 8:
                            Ejercicio8();
                            break;
                        case 9:
                            Ejercicio9();
                            break;
                        case 10:
                            Ejercicio10();
                            break;
                        case 11:
                            Ejercicio11();
                            break;
                        case 12: //salir
                            finishProcess = true;
                            break;
                        default:
                            Console.WriteLine("Opción inválida.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrada inválida.");
                }

                if (finishProcess)
                {
                    Console.WriteLine("\nFin. Presioná cualquier tecla para salir...");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("\nPresioná Enter para volver al menú...");
                    Console.ReadLine();
                }
            }
        }

        static void Title(string text)
        {
            Console.Clear();
            Console.WriteLine($"═══ {text} ═══");
        }

        static void Section(string text)
        {
            Console.Clear();
            Console.WriteLine($"\n--- {text} ---");
        }


        // Ejercicio 1
        static void Ejercicio1()
        {
            Section("Ejercicio 1: Promedio de notas");
            // Snotas almacenadas
            var notas = new List<double> { 8.5, 9.0, 7.2, 6.5, 10.0, 8.1, 7.9, 9.3, 5.0, 8.8 };

            Console.WriteLine("Notas de los exámenes:");
            Console.WriteLine(string.Join(", ", notas));

            // Calcular promedio
            double promedio = notas.Average();

            Console.WriteLine($"\nPromedio resultante: {promedio:F2}"); 
        }

        // 2. Ejercicio 2
        static void Ejercicio2()
        {
            Section("Ejercicio 2: Conteo de mayores de edad");
            // lista de edades
            var edades = new List<int> { 25, 17, 18, 33, 16, 45, 19, 20, 21, 14, 18, 50, 60, 12, 22, 17, 19, 31, 28, 40 };

            int mayores = edades.Count(e => e >= 18);
            int menores = edades.Count(e => e < 18);
           

            Console.WriteLine($"Total de personas: {edades.Count}");
            Console.WriteLine($"Mayores de edad (>= 18): {mayores}");
            Console.WriteLine($"Menores de edad (< 18): {menores}");
        }

        // Ejercicio 3
        static void Ejercicio3()
        {
            Section("Ejercicio 3: Nombre más largo y corto");
            var nombres = new List<string> { "Juan", "Sebastián", "Luis", "Alejandro", "Maia", "Constantino", "Pepe" };

            Console.WriteLine("Lista de nombres: " + string.Join(", ", nombres));

            if (nombres.Count == 0)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            string masLargo = nombres.OrderByDescending(n => n.Length).First();
            string masCorto = nombres.OrderBy(n => n.Length).First();

            Console.WriteLine($"\nNombre con más letras: {masLargo} (Largo: {masLargo.Length})");
            Console.WriteLine($"Nombre con menos letras: {masCorto} (Largo: {masCorto.Length})");
        }

        // Ejercicio 4
        static void Ejercicio4()
        {
            Section("Lista de supermercado");
            
            var listaSuper = new List<string> { "Leche", "Pan", "Huevos", "Queso" };

            var compradosNoEstaban = new List<string>();
            var compradosSiEstaban = new List<string>(); // Los que quitamos de la lista original

            Console.WriteLine("Lista de súper original: " + string.Join(", ", listaSuper));
            Console.WriteLine("Ingresá productos o 'fin' para salir");

            string input = "";
            while (true)
            {
                Console.Write("Producto: ");
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) continue;
                if (input.ToLower() == "fin") break;

                string item = input.Trim();
                string itemEnLista = listaSuper.FirstOrDefault(i => i.Equals(item, StringComparison.OrdinalIgnoreCase));

                if (itemEnLista != null) // Si está 
                {
                    listaSuper.Remove(itemEnLista);
                    compradosSiEstaban.Add(itemEnLista);
                    Console.WriteLine($" -> Si estaba. Se quito '{itemEnLista}' de la lista.");
                }
                else // No está
                {
                    compradosNoEstaban.Add(item);
                    Console.WriteLine($" -> No estaba. Se agrego '{item}' a la lista de 'comprados extra'.");
                }
            }

            Console.WriteLine("\n Resumen Final");
            Console.WriteLine("Elementos que NO compro:");
            Console.WriteLine(listaSuper.Count > 0 ? string.Join(", ", listaSuper) : "(Ninguno)");

            Console.WriteLine("\nElementos que COMPRO pero NO estaban en la lista:");
            Console.WriteLine(compradosNoEstaban.Count > 0 ? string.Join(", ", compradosNoEstaban) : "(Ninguno)");

            Console.WriteLine("\n(Opcional) Todos los elementos que el usuario compro:");
            var todosComprados = compradosSiEstaban.Concat(compradosNoEstaban);
            Console.WriteLine(todosComprados.Any() ? string.Join(", ", todosComprados) : "(Ninguno)");
        }

        // Ejercicio 5
        static void Ejercicio5()
        {
            Section("Ejercicio 5: Matriz 5x5");
            int filas = 5;
            int cols = 5;
            char[,] matriz = new char[filas, cols];

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if ((i + j) % 2 == 0)
                    {
                        matriz[i, j] = 'P'; // Par
                    }
                    else
                    {
                        matriz[i, j] = 'I'; // Impar
                    }
                }
            }

            // Imprimir la matriz
            Console.WriteLine("Matriz resultante");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(matriz[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        // Ejercicio 6
        static void Ejercicio6()
        {
            Section("Ejercicio 6: Matriz de temperaturas");
            int filas = 5; // semanas
            int cols = 7; // dias
            int[,] temps = new int[filas, cols];
            string[] dias = { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" };

            int diaMes = 1;
            Console.WriteLine("Matriz de temperaturas (Mayo):");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (diaMes <= 31)
                    {
                        temps[i, j] = rand.Next(7, 39); // 7 a 38
                        diaMes++;
                    }
                    else
                    {
                        temps[i, j] = 0; 
                    }
                    Console.Write($"{temps[i, j],-4}"); // Ime quedaba muy junto asi que puse un padding
                }
                Console.WriteLine();
            }

            
            int altaMes = -1;
            int semAltaMes = -1;
            int diaAltaMes = -1;

            Console.WriteLine("\n--- Analisis por Semana");
            for (int i = 0; i < filas; i++)
            {
                int tempAltaSem = -1;
                int tempBajaSem = 100;
                int diaAlta = -1;
                int diaBaja = -1;
                double sumaSem = 0;
                int diasValidos = 0;

                for (int j = 0; j < cols; j++)
                {
                    int tempActual = temps[i, j];
                    if (tempActual == 0) continue;

                    sumaSem += tempActual;
                    diasValidos++;

                    // alta/baja por semana
                    if (tempActual > tempAltaSem)
                    {
                        tempAltaSem = tempActual;
                        diaAlta = j;
                    }
                    if (tempActual < tempBajaSem)
                    {
                        tempBajaSem = tempActual;
                        diaBaja = j;
                    }

                    //  temp mas alta del mes
                    if (tempActual > altaMes)
                    {
                        altaMes = tempActual;
                        semAltaMes = i;
                        diaAltaMes = j;
                    }
                }

                if (diasValidos > 0)
                {
                    Console.WriteLine($"\nSemana {i + 1}:");
                    Console.WriteLine($"  a. Temp. Alta: {tempAltaSem}°C (Dia: {dias[diaAlta]})");
                    Console.WriteLine($"  a. Temp. Baja: {tempBajaSem}°C (Dia: {dias[diaBaja]})");
                    Console.WriteLine($"  b. Promedio: {(sumaSem / diasValidos):F2}°C");
                }
            }

            // c. Resultado alta del mes
            Console.WriteLine("\n--- Analisis del Mes ---");
            Console.WriteLine($"c. Temp. mas alta del mes: {altaMes}°C");
            Console.WriteLine($"   Se produjo el: {dias[diaAltaMes]} de la Semana {semAltaMes + 1}");
        }

        // Ejercicio 7
        static void Ejercicio7()
        {
            Section("Ejercicio 7: Tablas de multiplicar");
            // la hago de 10x10 para incluir header de  0-9
            int[,] tablas = new int[10, 10];

            for (int i = 0; i < 10; i++)
            {
                tablas[i, 0] = i;
                tablas[0, i] = i;
            }

            // Calcular resultado usando los headers
            for (int i = 1; i < 10; i++)
            {
                for (int j = 1; j < 10; j++)
                {
                    tablas[i, j] = tablas[i, 0] * tablas[0, j];
                }
            }

            Console.WriteLine("Matriz de tablas de multiplicar:");
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    Console.Write($"{tablas[i, j],-4} ");
                }
                Console.WriteLine();
            }
        }

        // Ejercicio 8
        static void Ejercicio8()
        {
            Section("Ejercicio 8: Buscar la X");
            int tam = 10;
            char[,] tableroReal = new char[tam, tam];
            char[,] tableroJugador = new char[tam, tam];
            int cantX = 15; 
            int fallos = 3;
            int aciertos = 0;

            for (int i = 0; i < tam; i++)
            {
                for (int j = 0; j < tam; j++)
                {
                    tableroReal[i, j] = '*';
                    tableroJugador[i, j] = '?'; // '?' = no descubierto
                }
            }

            for (int k = 0; k < cantX; k++)
            {
                int f = rand.Next(0, tam);
                int c = rand.Next(0, tam);
                if (tableroReal[f, c] == 'X')
                {
                    k--; // intentar de nuevo si ya habia una X
                }
                else
                {
                    tableroReal[f, c] = 'X';
                }
            }

            Console.WriteLine($"Juego: Encontrá las {cantX} 'X' escondidas. Tenés {fallos} intentos fallidos.");

            while (fallos > 0 && aciertos < cantX)
            {
                Console.WriteLine("\nTu Tablero");
                Console.Write("   "); 
                for (int k = 0; k < tam; k++) Console.Write(k + " ");
                Console.WriteLine();
                for (int i = 0; i < tam; i++)
                {
                    Console.Write(i + " |"); 
                    for (int j = 0; j < tam; j++)
                    {
                        Console.Write(tableroJugador[i, j] + " ");
                    }
                    Console.WriteLine();
                }

                Console.WriteLine($"\nAciertos: {aciertos}/{cantX} | Fallos restantes: {fallos}");

                // Pedir input
                int fila = -1, col = -1;
                while (true)
                {
                    Console.Write("Ingresa FILA (0-9): ");
                    if (int.TryParse(Console.ReadLine(), out fila) && fila >= 0 && fila < tam) break;
                    Console.WriteLine("Invalido.");
                }
                while (true)
                {
                    Console.Write("Ingresa COLUMNA (0-9): ");
                    if (int.TryParse(Console.ReadLine(), out col) && col >= 0 && col < tam) break;
                    Console.WriteLine("Invalido.");
                }

                // Evaluar tiro
                if (tableroJugador[fila, col] != '?')
                {
                    Console.WriteLine("Ya intentaste en esa casilla!");
                    continue;
                }

                if (tableroReal[fila, col] == 'X')
                {
                    Console.WriteLine(" ACERTASTE! ");
                    tableroJugador[fila, col] = 'X';
                    aciertos++;
                }
                else
                {
                    Console.WriteLine(" FALLASTE! ");
                    tableroJugador[fila, col] = 'O'; // 'O' = fallo
                    fallos--;
                }
            }

            if (aciertos == cantX)
            {
                Console.WriteLine("\nFELICIDADES! Encontraste todas las X");
            }
            else
            {
                Console.WriteLine("\nFIN DEL JUEGO. Te quedaste sin intentos");
            }

            Console.WriteLine("\nTablero real (* = nada, X = escondido):");
            for (int i = 0; i < tam; i++)
            {
                for (int j = 0; j < tam; j++)
                {
                    Console.Write(tableroReal[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        // Ejercicio 9
        static void Ejercicio9()
        {
            Section("Ejercicio 9: Diccionario de calificaciones");
            var calificaciones = new Dictionary<string, double>();

            // alumnos y notas
            calificaciones.Add("Ana", 8.5);
            calificaciones["Luis"] = 5.0; // alternativa de la sintaxis (me gusta mas)
            calificaciones["Juan"] = 9.2;
            calificaciones["Sofia"] = 7.1;
            calificaciones["Pedro"] = 4.0;

            Console.WriteLine("Alumnos y notas:");
            foreach (var kvp in calificaciones) // KeyValuePair<string, double>
            {
                Console.WriteLine($"- {kvp.Key}: {kvp.Value}");
            }

            // promedio general
            double promedio = calificaciones.Values.Average();
            Console.WriteLine($"\nb. Promedio general: {promedio:F2}");

            // mejor y peor nota
            double mejorNota = calificaciones.Values.Max();
            double peorNota = calificaciones.Values.Min();

            string mejorAlumno = calificaciones.First(kvp => kvp.Value == mejorNota).Key;
            string peorAlumno = calificaciones.First(kvp => kvp.Value == peorNota).Key;

            Console.WriteLine($"c. Mejor nota: {mejorNota:F2} (Alumno: {mejorAlumno})");
            Console.WriteLine($"c. Peor nota: {peorNota:F2} (Alumno: {peorAlumno})");
        }

        // Ejercicio 10
        static void Ejercicio10()
        {
            Section("Ejercicio 10: Cola de ventanilla (Queue)");
            var fila = new Queue<string>();

            // a. Encolar nombres
            fila.Enqueue("Cliente Ana");
            fila.Enqueue("Cliente Luis");
            fila.Enqueue("Cliente María");
            fila.Enqueue("Cliente Juan");

            Console.WriteLine("Clientes en la fila: " + string.Join(", ", fila));
            Console.WriteLine("Abriendo ventanilla");

            // atender (desencolar)
            while (fila.Count > 0)
            {
                Console.WriteLine("\n...Llamando al siguiente...");
                string clienteAtendido = fila.Dequeue();

                Console.WriteLine($"Atendiendo a: {clienteAtendido}");
                Console.WriteLine($"Quedan en la fila: {fila.Count}");

                System.Threading.Thread.Sleep(1000); // Pausa de 1 seg para simular atencion
            }

            Console.WriteLine("\n Ventanilla cerrada (fila vacia) ");
        }

        // Ejercicio 11 (EXTRA)
        static void Ejercicio11()
        {
            Section("Ejercicio 11: Inventario ");

            var productosDisponibles = new List<string>();
            var stock = new Dictionary<string, int>();
            var historial = new Stack<string>();

            // datos de ejemplo pre-agregados
            productosDisponibles.Add("Manzana");
            stock["Manzana"] = 10;
            productosDisponibles.Add("Leche");
            stock["Leche"] = 20;
            historial.Push("10x Manzana");
            historial.Push("20x Leche");
            // ----------------------------------------------------

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\nSistema de Inventario");
                Console.WriteLine("1. Agregar producto (nuevo o existente)");
                Console.WriteLine("2. Vender producto");
                Console.WriteLine("3. Mostrar inventario actual");
                Console.WriteLine("4. Mostrar ultimas 3 acciones");
                Console.WriteLine("5. Volver al menu principal");
                Console.Write("Elige una opcion: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        // agregar un producto y su cantidad
                        Console.Write("Nombre del producto: ");
                        string prodAgregar = Console.ReadLine().Trim();
                        Console.Write("Cantidad a agregar: ");
                        if (int.TryParse(Console.ReadLine(), out int cantAgregar) && cantAgregar > 0)
                        {
                            if (stock.ContainsKey(prodAgregar))
                            {
                                // si ya se encuentra se suma al stock existente
                                stock[prodAgregar] += cantAgregar;
                                Console.WriteLine($"Stock actualizado: {prodAgregar} tiene {stock[prodAgregar]} unidades.");
                            }
                            else
                            {
                                // producto nuevo
                                productosDisponibles.Add(prodAgregar); 
                                stock[prodAgregar] = cantAgregar;     
                                Console.WriteLine($"Producto nuevo agregado: {prodAgregar} ({cantAgregar} unidades).");
                            }
                            historial.Push($"AGREGAR: {cantAgregar}x {prodAgregar}");
                        }
                        else
                        {
                            Console.WriteLine("Cantidad invalida.");
                        }
                        break;

                    case "2":
                        Console.Write("producto a vender: ");
                        string prodVender = Console.ReadLine().Trim();

                        if (!stock.ContainsKey(prodVender))
                        {
                            Console.WriteLine("Error: Ese producto no existe");
                            historial.Push($"FALLO VENTA: {prodVender}");
                            continue; // Vuelve al menú
                        }

                        Console.Write("Cantidad a vender: ");
                        if (int.TryParse(Console.ReadLine(), out int cantVender) && cantVender > 0)
                        {
                            if (stock[prodVender] >= cantVender)
                            {
                                stock[prodVender] -= cantVender;
                                Console.WriteLine($"Venta exitosa. Stock restante de {prodVender}: {stock[prodVender]}");
                                historial.Push($"VENDER: {cantVender}x {prodVender}");
                            }
                            else
                            {
                                // sin stock
                                Console.WriteLine($"Error: Stock insuficiente. Solo quedan {stock[prodVender]} unidades de {prodVender}.");
                                historial.Push($"FALLO VENTA: {cantVender}x {prodVender}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Cantidad invalida.");
                        }
                        break;

                    case "3":
                        // inventario
                        Console.WriteLine("\nInventario actual");
                        if (productosDisponibles.Count == 0)
                        {
                            Console.WriteLine("El inventario esta vacío.");
                        }
                        else
                        {
                            foreach (string producto in productosDisponibles)
                            {
                                Console.WriteLine($"- {producto}: {stock[producto]} unidades");
                            }
                        }
                        break;

                    case "4":
                        // ultimas 3 acciones
                        Console.WriteLine("\nUltimas 3 Acciones");
                        if (historial.Count == 0)
                        {
                            Console.WriteLine("No hay acciones registradas.");
                        }
                        else
                        {
                            foreach (var accion in historial.Take(3))
                            {
                                Console.WriteLine($"> {accion}");
                            }
                        }
                        break;

                    case "5":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("Opción invalida.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("...presiona Enter para continuar...");
                    Console.ReadLine();
                    Console.Clear(); // Limpia la consola
                }
            }
        }
    }
}