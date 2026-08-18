using System.Reflection.PortableExecutable;

public class TV
{
    private string _cor;
    private string _formato;
    private int _peso;

    public TV (string cor,string formato, int peso)
    {
        _cor = cor;
        _formato = formato;
        _peso = peso;
    }
    
    public string getCor() { return _cor; }

    public void setCor (String cor)
{
    this._cor = cor;
}

public void assistir()
    {
        Console.WriteLine("Assistindo ...");
    }

   public void decorar()
    {
        Console.WriteLine("TV está decorando");
    } 

public string getFormato() { return _formato; }

    public void setformato (String formato)
{
    this._formato = formato;
}

public void retangular()
    {
        Console.WriteLine("TV é retangular");
    } 


}
