using System;
using System.Collections.Generic;
using System.Diagnostics;
namespace _09052026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //creamos el array con un espacio para 100,000 personas
            string[] estudiantesArray = new string[100000];
            //creamos la tabla hash determinando los datos int y string
            Dictionary<int, string> estudiantesDictionary = new Dictionary<int, string>();
            //Declaramos un array con nombres
        string[] nombres =
        {
            "Juan", "Carlos", "Luis", "Pedro", "Mario",
            "Diego", "Jose", "Andres", "Miguel", "Fernando",
            "Maria", "Ana", "Sofia", "Lucia", "Valeria",
            "Camila", "Gabriela", "Daniela", "Paola", "Andrea",
            "Ricardo", "Alejandro", "Javier", "Emilio", "Raul",
            "Cristian", "Oscar", "Manuel", "Pablo", "Sebastian",
            "Isabel", "Fernanda", "Claudia", "Rosa", "Carmen",
            "Patricia", "Monica", "Victoria", "Natalia", "Elena"
        };
            //Declaramos un array con los apellidos
        string[] apellidos =
        {
            "Lopez", "Garcia", "Perez", "Hernandez", "Ramirez",
            "Gomez", "Torres", "Castillo", "Morales", "Vasquez",
            "Mendez", "Reyes", "Cruz", "Ortega", "Rojas",
            "Flores", "Santos", "Aguilar", "Molina", "Rivera",
            "Alvarez", "Herrera", "Castro", "Romero", "Chavez",
            "Mejia", "Fuentes", "Navarro", "Cabrera", "Escobar",
            "Pineda", "Salazar", "Cortez", "Arias", "Campos",
            "Valdez", "Vega", "Leon", "Marroquin", "Zamora",
            "Padilla", "Estrada", "Sandoval", "Barrios", "Serrano",
            "Juarez", "Godinez", "Cardona", "Cifuentes", "Lemus"
        };
            //determinamos una un int para recorrer las posiciones
        int posicion = 0;
            //Primer for para recorrerar cada uno de los nombres del string
        for (int i = 0; i < nombres.Length; i++)
        {
                //Segundo for que correrará todos los apellidos del string
            for (int j = 0; j < apellidos.Length; j++)
            {
                    //Tercer for para recorrer nuevamente los apellidos
                for (int k = 0; k < apellidos.Length; k++)
                {
                        //generamos una cadena de texto que contendrá un nombre y dos apellidos
                    string nombreCompleto = $"{nombres[i]} {apellidos[j]} {apellidos[k]}";
                        //agregamos el nombre al array
                    estudiantesArray[posicion] = nombreCompleto;
                        //agreamos el nombre a la tabla hash
                    estudiantesDictionary.Add(posicion + 1, nombreCompleto);
                        //incrementamos en uno la posición
                    posicion++;
                        //determinamos la condiciones necesaria para terminar el ciclo for cuando esté lleno
                    if (posicion == estudiantesArray.Length)
                        break;
                }
                if (posicion == estudiantesArray.Length)
                    break;
            }
            if (posicion == estudiantesArray.Length)
                break;
        }
            //determinamos la variable para nuestro ciclo while
            bool respuesta = true;
            //generamos ciclo do-while para realizar el menú
            do
            {
                //pedimos el ID a buscar
                Console.WriteLine("Ingrese el ID del estudiante a buscar: ");
                int idBuscado = Convert.ToInt32(Console.ReadLine());
                //obtenemos el nombre del estudiante a buscar
                string nombreBuscado = estudiantesArray[idBuscado - 1];

                Console.Clear();
                Stopwatch tiempo = new Stopwatch();

                // Comenzamos a buscar en el array 
                tiempo.Start();
                //buscamos el nombre dentro del arreglo
                int posicionEncontrada = Array.IndexOf(estudiantesArray, nombreBuscado);

                tiempo.Stop();

                Console.WriteLine("Persona encontrada: "+ estudiantesArray[posicionEncontrada]);
                Console.WriteLine("Tiempo en milisegundos con Arrays: " + tiempo.Elapsed.TotalMilliseconds);
              

                // Buscamos en Dictionary por ID
                tiempo.Restart();
                //buscamos el estudiante dentro del dictionary usando el ID
                bool encontradoDictionary = estudiantesDictionary.TryGetValue(idBuscado, out string nombreEncontrado);

                tiempo.Stop();

                Console.WriteLine("Tiempo en milisegundos con Dictionary: " + tiempo.Elapsed.TotalMilliseconds);
                Console.ReadLine();
                Console.Clear();
                //verificamos si repetimos el ciclo
                Console.WriteLine("Desea buscar otro NIT? Si = 1; No = 0");
                int res = Convert.ToInt32(Console.ReadLine());
                //ciclo que sirve como validación de las opciones válidas
                while (res > 1 || res < 0)
                {
                    Console.WriteLine("Ingrese un valor valido: ");
                    res = Convert.ToInt32(Console.ReadLine());
                }
                //comparamos la respuesta del ciclo
                if (res == 0)
                {
                    respuesta = false;
                }
            } while (respuesta);
        
        }
    }
}
