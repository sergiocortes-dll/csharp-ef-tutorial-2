# Herencia

Creamos la clase abstracta [Persona.cs](Models/Persona.cs) para que [Estudiante.cs](Models/Estudiante.cs) y [Instructor.cs](Models/Instructor.cs) hereden las propiedades y métodos comunes.

Pero...

¿Qué pasa si queremos asegurar que el `Correo` siempre esté en minúsculas y sea válido?

¿Cómo protegemos esos datos de ser modificados directamente de forma incorrecta?