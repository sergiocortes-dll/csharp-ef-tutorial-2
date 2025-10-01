namespace Herencia.Models;

// La clase es abstracta para evitar crear instancias directas
public abstract class Persona
{
    // Propiedades comunes
    public int Id { get; set; }
    
    // Nombres de propiedades y tipos claros
    public string Nombre { get; set; } = string.Empty;
    
    // Correo ya no es una propiedad automática - Nos preparamos para el encapsulamiento
    protected string _correo = string.Empty;
    
    // Método común
    // Forzamos a las derivadas a implementarlo
    public abstract void MostrarDetalles();
}