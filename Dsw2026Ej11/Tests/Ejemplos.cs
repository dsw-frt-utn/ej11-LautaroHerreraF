using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Tests;


internal class Ejemplos
{
    //Agregar 3 alumnos a la lista
    //Listar por consola los alumnos
    //Buscar por nombre un alumno que exista y mostrar por consola
    //Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
    //Eliminar un alumno y listar por consola los alumnos
    //Eliminar el primer elemento de la lista y listar por consola los alumnos
    public static void EjemploList()
    {
        var casoList = new CasoList();

        Alumno a1 = new Alumno(58305, "Lautaro Herrera", 7);
        Alumno a2 = new Alumno(57931, "Lucia Hidalgo", 9);
        Alumno a3 = new Alumno(57782, "Lucio Vega", 8);

        casoList.AgregarAlumnos(a1);
        casoList.AgregarAlumnos(a2);
        casoList.AgregarAlumnos(a3);

        Console.WriteLine("Lista de alumnos");
        foreach (Alumno a in casoList.RetList())
        {
            Console.WriteLine(a);
        }

        Console.WriteLine("Alumno existente");
        Alumno? existente = casoList.BucarAlumnos("Lucia Hidalgo");
        Console.WriteLine(existente);

        Console.WriteLine("Alumno no existente");
        Alumno? noexistente = casoList.BucarAlumnos("Lucas Ferreyra");
        if(noexistente == null)
        {
            Console.WriteLine("No existe");
        }

        Console.WriteLine("Eliminar alumno");
        casoList.EliminarAlumno(a3);
        foreach (Alumno a in casoList.RetList())
        {
            Console.WriteLine(a);
        }


        Console.WriteLine("Eliminar primer elemento");
        casoList.EliminarPosicion(0);
        foreach (Alumno a in casoList.RetList())
        {
            Console.WriteLine(a);
        }

    }

    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {

        var CasoDictionary = new CasoDictionary();
        var Alumno1 = new Alumno(123, "Guerineao Tomas", 7);
        var Alumno2 = new Alumno(456, "Ferreyra Lucas", 4);
        var Alumno3 = new Alumno(789, "Llevara Virginia", 9);

        CasoDictionary.AgregarAlumno(Alumno1);
        CasoDictionary.AgregarAlumno(Alumno2);
        CasoDictionary.AgregarAlumno(Alumno3);

        Console.WriteLine("Lista de alumnos");
        var listarAlumnos = CasoDictionary.RetDic();
        foreach (var alumno in listarAlumnos.Values)
        {
            Console.WriteLine($"Alumno : {alumno}");
        }

        Console.WriteLine("Alumno existente");
        var buscarAlumno = CasoDictionary.BuscarAlumno(789);
        Console.WriteLine(buscarAlumno);

        Console.WriteLine("Alumno no existente");
        var buscarnoexiste = CasoDictionary.BuscarAlumno(100);
        if( buscarnoexiste == null)
        {
            Console.WriteLine($"No existe");
        }

        Console.WriteLine("Eliminar alumno");
        CasoDictionary.EliminarAlumno(123);
        foreach(var alumno in listarAlumnos.Values)
        {
            Console.WriteLine($"Alumno : {alumno}");
        }


    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {
        var CasoLinq = new CasoLinq();
        Console.WriteLine($"Primeo Libro");
        var primerLibro = CasoLinq.GetPrimero();
        Console.WriteLine($"{primerLibro.Id} - {primerLibro.Titulo} - {primerLibro.Precio} ");

        Console.WriteLine($"Ultimo Libro");
        var ultimoLibro = CasoLinq.GetUltimo();
        Console.WriteLine($"{ultimoLibro.Id} - {ultimoLibro.Titulo} - {ultimoLibro.Precio}");

        Console.WriteLine($"Suma de precios");
        var sumaPrecio = CasoLinq.GetTotalPrecios();
        Console.WriteLine($"{sumaPrecio}");

        Console.WriteLine($"Promedio de precios");
        var promedio = CasoLinq.GetPromedioPrecios();
        Console.WriteLine($"{promedio}");

        Console.WriteLine($"Listar Libros con id mayor a 15");
        var listar = CasoLinq.GetListById();
        foreach (Libro l in listar)
        {
            Console.WriteLine($"{l.Id} - {l.Titulo} - {l.Precio}");
        }

        Console.WriteLine($"Listar Libros con nombre y precio");
        var listnompre = CasoLinq.GetLibros();
        foreach (var Libro in listnompre)
        {
            Console.WriteLine($"{Libro}");
        }

        Console.WriteLine($"Mayor precio");
        var mayorprecio = CasoLinq.GetMayorPrecio();
        Console.WriteLine($"{mayorprecio.Id} - {mayorprecio.Titulo} - {mayorprecio.Precio}");

        Console.WriteLine($"Menor precio");
        var menorPrecio = CasoLinq.GetMenorPrecio();
        Console.WriteLine($"{menorPrecio.Id} - {menorPrecio.Titulo} - {menorPrecio.Precio}");

        Console.WriteLine($"Libros con precio mayor al promedio");
        var maypro = CasoLinq.GetMayorPromedio();
        foreach (var Libro in maypro)
        {
        Console.WriteLine($"{Libro.Id}  -  {Libro.Titulo}  -  {Libro.Precio}");
        }
       
        Console.WriteLine($"Ordenados por titulo");
        var ordtitulo = CasoLinq.GetLibrosOrdenados();
        foreach(var Libro in ordtitulo)
        {
        Console.WriteLine($"{Libro.Titulo} - {Libro.Id} - {Libro.Precio}");
        }
        

    }
}
