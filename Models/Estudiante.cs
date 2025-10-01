namespace Herencia.Models;

public class Estudiante : Persona // HERENCIA
{
    public DateTime FechaInscripcion { get; set; }
    
    // Métodos de estudiante
    public override void MostrarDetalles()
    {
        Console.WriteLine($"Estudiante: {Nombre} (ID: {Id}) - Inscrito el: {FechaInscripcion}");
    }
    
    // *El Correo se definirá después en la clase base usando Encapsulamiento*
}