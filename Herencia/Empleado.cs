namespace Herencia
{
    internal class Empleado : Persona
    {
        private string Cargo { get; set; }
        private decimal Salario { get; set; }

        public Empleado(int idPersona, string nombre, string cargo, decimal salario) : base(idPersona, nombre)
        {
            Cargo = cargo;
            Salario = salario;
        }

        public override string ToString()
        {
            return $"Empleado: {Cargo}, Salario: {Salario}";
        }
    }
}