namespace Herencia.Models;

public class Instructor : Persona // HERENCIA
{
    public DateTime FechaContratacion { get; set; }
    
    // Métodos de Instructor
    public override void MostrarDetalles()
    {
        Console.WriteLine($"Instructor: {Nombre} (ID: {Id}) - Contratación: {FechaContratacion}");
    }
    // *El CorreoElectronico se definirá después en la clase base usando Encapsulamiento*
}