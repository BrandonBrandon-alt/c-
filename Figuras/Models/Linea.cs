class Linea : Figura, IDibujable
{
    public Linea(string color, string grosorLineal) : base(color, grosorLineal)
    {
    }

    public override double CalcularArea()
    {
        throw new NotImplementedException();
    }
}