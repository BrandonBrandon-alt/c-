class Rectangulo : Figura, IDibujable
{
    public Rectangulo(string color, string grosorLineal) : base(color, grosorLineal)
    {
        
    }

    public override double CalcularArea()
    {
        throw new NotImplementedException();
    }
}