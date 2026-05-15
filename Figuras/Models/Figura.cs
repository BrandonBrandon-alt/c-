public abstract class Figura : IDibujable
{
    public String color { get; set; }
    public String GrosorLineal { get; set; }

    public Figura(String color, String grosorLineal)
    {
        this.color = color;
        this.GrosorLineal = grosorLineal;
    }

    public void Dibujar()
    {
        Console.WriteLine("Dibujando una figura...");
    }

    public abstract double CalcularArea(); 
    
    
}