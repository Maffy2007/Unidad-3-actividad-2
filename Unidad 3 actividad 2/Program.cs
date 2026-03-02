class Program
{
    static void Error()
    {
        Console.WriteLine(" Entrada inválida. Ingrese un número entero.\n");
    }

    static int validar(string mensaje)
    {
        int valor;
        while (true)
        {
            try
            {
                Console.Write(mensaje);
                valor = int.Parse(Console.ReadLine());
                if (valor < 0)
                {
               Console.WriteLine("No puede ser negativa \n");
                    continue;
                }
                return valor;
            }
            catch (FormatException)
            {
                Error();
            }
        }
    }
    static void Main(string[] args)
    {
        // Declaración de variables
        int cantidadPersonas = 0;
        int edad = 0;
        string nombre;

        // Validar cantidad de personas
        cantidadPersonas = validar("ingrese la cantidad de personas:");

        // CASO: SOLO UNA PERSONA
        if (cantidadPersonas == 1)
        {
            Console.Write("\nNombre: ");
            nombre = Console.ReadLine();

            edad = validar("edad: ");

            if (edad >= 18)
            {
                Console.WriteLine($"\n{nombre} es mayor de edad.");
            }
            else
            {
                Console.WriteLine($"\n{nombre} es menor de edad.");
            }

        }
        else
        {
            List<string> nombres = new List<string>();
            List<int> edades = new List<int>();
            // DOS O MÁS PERSONAS
            for (int i = 0; i < cantidadPersonas; i++)
            {
                Console.WriteLine($"\nPersona #{i + 1}");

                Console.Write("Nombre: ");
                nombre = Console.ReadLine();
                nombres.Add(nombre);

                edad = validar("Edad: ");
                edades.Add(edad);
            }

            // Lista personas mayores
            Console.WriteLine("\n--- Lista personas mayores ---");
            for (int i = 0; i < nombres.Count; i++)
            {
                if (edades[i] >= 18)
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }
            }

            // Lista personas menores
            Console.WriteLine("\n--- Lista personas menores ---");
            for (int i = 0; i < nombres.Count; i++)
            {
                if (edades[i] < 18)
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }
            }
        }
    }
}