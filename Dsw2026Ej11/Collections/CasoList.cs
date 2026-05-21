namespace Dsw2026Ej11.Collections;

using Dsw2026Ej11.Domain;

//Crear un campo que represente una lista de alumnos (List<>)
//Incluir un método para agregar alumnos a la lista
//Incluir un método para retornar la lista
//Incluir un método para buscar un alumno por nombre
//Incluir un método para eliminar un alumno (debe recibir un alumno)
//Incluir un método para eliminar un alumno en una determinada posición de la lista
public class CasoList
{
    private List<Alumno>alumnos = new List<Alumno>();

    public void AgregarAlumnos(Alumno alumno)
    {
        alumnos.Add(alumno);
    }

    public List<Alumno> RetList()
    {
        return alumnos;
    }

    public Alumno? BucarAlumnos(string? nombre)
    {
        foreach (Alumno a in alumnos)
        {
            if (a.Nombre == nombre)
            {
                return a;
            }

         }
          return null; 
        
    }

    public void EliminarAlumno (Alumno alumno)
    {
        foreach (Alumno a in alumnos)
        {
            if(a == alumno)
            {
                alumnos.Remove(a);
                return; 
            }
        }
    }

    public void EliminarPosicion (int posicion)
    {
        if (posicion >= 0 && posicion < alumnos.Count)
        {
            alumnos.RemoveAt(posicion);

        }
        else
        {
            Console.WriteLine("posicion Incorrecta");
        }
    }
}
