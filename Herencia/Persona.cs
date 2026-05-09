namespace Herencia
{
    internal class Persona
    {
        private int IdPersona { get; set; }
        private string Nombre { get; set; }

        public Persona(int idPersona, string nombre)
        {
            IdPersona = idPersona;
            Nombre = nombre;
        }
    }
}