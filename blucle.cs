using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        bool jugarOtraVez = true;
        
        while (jugarOtraVez)
        {
            Console.WriteLine("🎮 JUEGO: ADIVINA EL NÚMERO - VERSIÓN 2 🎮");
            Console.WriteLine("==========================================");
            
            // Pedir número máximo con validación
            int numeroMaximo = 0;
            bool numeroValido = false;
            
            while (!numeroValido)
            {
                Console.Write("Ingresa el número máximo (o 'S' para salir): ");
                string respuesta = Console.ReadLine();
                
                if (respuesta.ToUpper() == "S")
                {
                    Console.WriteLine("¡Gracias por jugar! 👋");
                    return;
                }
                
                if (int.TryParse(respuesta, out numeroMaximo))
                {
                    if (numeroMaximo > 0)
                    {
                        numeroValido = true;
                    }
                    else
                    {
                        Console.WriteLine("❌ El número debe ser mayor que cero. Intenta otra vez.");
                    }
                }
                else
                {
                    Console.WriteLine("❌ Debes ingresar un número válido. Intenta otra vez.");
                }
            }
            
            // Pedir nivel de dificultad
            int intentosMaximos = 0;
            bool nivelValido = false;
            
            while (!nivelValido)
            {
                Console.WriteLine("\nSelecciona el nivel de dificultad:");
                Console.WriteLine("1 - Fácil (10 intentos)");
                Console.WriteLine("2 - Medio (5 intentos)");
                Console.WriteLine("3 - Difícil (3 intentos)");
                Console.Write("Elige (1-3 o 'S' para salir): ");
                
                string nivel = Console.ReadLine();
                
                if (nivel.ToUpper() == "S")
                {
                    Console.WriteLine("¡Gracias por jugar! 👋");
                    return;
                }
                
                if (int.TryParse(nivel, out int opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            intentosMaximos = 10;
                            nivelValido = true;
                            break;
                        case 2:
                            intentosMaximos = 5;
                            nivelValido = true;
                            break;
                        case 3:
                            intentosMaximos = 3;
                            nivelValido = true;
                            break;
                        default:
                            Console.WriteLine("❌ Opción no válida. Elige 1, 2 o 3.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("❌ Debes ingresar un número válido.");
                }
            }
            
            // Generar número secreto
            Random generador = new Random();
            int numeroSecreto = generador.Next(0, numeroMaximo + 1);
            
            // Lista para guardar los intentos
            List<int> intentosUsuario = new List<int>();
            
            Console.WriteLine($"\n¡He elegido un número entre 0 y {numeroMaximo}!");
            Console.WriteLine($"Tienes {intentosMaximos} intentos para adivinarlo.");
            
            bool adivinado = false;
            int intentos = 0;
            
            // Bucle principal del juego
            while (intentos < intentosMaximos && !adivinado)
            {
                Console.Write($"\nIntento #{intentos + 1}: Adivina el número (o 'S' para salir): ");
                string respuestaUsuario = Console.ReadLine();
                
                if (respuestaUsuario.ToUpper() == "S")
                {
                    Console.WriteLine("¡Gracias por jugar! 👋");
                    return;
                }
                
                if (int.TryParse(respuestaUsuario, out int numeroAdivinado))
                {
                    intentosUsuario.Add(numeroAdivinado);
                    
                    if (numeroAdivinado == numeroSecreto)
                    {
                        adivinado = true;
                        Console.WriteLine("🎉 ¡FELICIDADES! ¡ADIVINASTE EL NÚMERO! 🎉");
                    }
                    else
                    {
                        intentos++;
                        if (numeroAdivinado < numeroSecreto)
                        {
                            Console.WriteLine("⬆️ El número secreto es MAYOR");
                        }
                        else
                        {
                            Console.WriteLine("⬇️ El número secreto es MENOR");
                        }
                        
                        Console.WriteLine($"Te quedan {intentosMaximos - intentos} intentos");
                    }
                }
                else
                {
                    Console.WriteLine("❌ Debes ingresar un número válido.");
                }
            }
            
            // Mostrar resultados finales
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("RESULTADO FINAL:");
            Console.WriteLine($"El número secreto era: {numeroSecreto}");
            Console.WriteLine($"Tus intentos: {string.Join(", ", intentosUsuario)}");
            
            if (!adivinado)
            {
                Console.WriteLine(" No lograste adivinar el número");
            }
            
            // Preguntar si quiere jugar otra vez
            Console.Write("\n¿Quieres jugar otra vez? (S/N): ");
            string jugarDeNuevo = Console.ReadLine();
            
            if (jugarDeNuevo.ToUpper() != "S")
            {
                jugarOtraVez = false;
                Console.WriteLine("¡Gracias por jugar! Hasta pronto 👋");
            }
            else
            {
                Console.Clear();
            }
        }
    }
}