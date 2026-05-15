public class Circulo : Figura, IDibujable
{
    public double Radio { get; set; }

    public Circulo(string color, string grosorLineal, double radio) : base(color, grosorLineal)
    {
        this.Radio = radio;
    }

    public override double CalcularArea()
    {
       return 0; 
    }
}