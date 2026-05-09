namespace Herencia
{
    internal class Cliente : Persona
    {
        private string Email { get; set; }
        private string Telefono { get; set; }

        public Cliente(int idPersona, string nombre, string email, string telefono) : base(idPersona, nombre)
        {
            Email = email;
            Telefono = telefono;
        }

        public override string ToString()
        {
            return $"Cliente: {Email}, Teléfono: {Telefono}";
        }
    }
}