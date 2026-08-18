public class Moto
{
    private string _modelo;
    private int _cilindrada;
    private string _cor;

    public Moto(string modelo, int cilindrada, string cor)
    {
        _modelo = modelo;
        _cilindrada = cilindrada;
        _cor = cor;
    }

    public string getModelo() { return _modelo; }

    public void setModelo(string modelo)
    {
        this._modelo = modelo;
    }

    public int getCilindrada() { return _cilindrada; }

    public void setCilindrada(int cilindrada)
    {
        this._cilindrada = cilindrada;
    }

    public string getCor() { return _cor; }

    public void setCor(string cor)
    {
        this._cor = cor;
    }

    public void acelerar()
    {
        Console.WriteLine("Acelerando e ouvindo o ronco do motor V-Twin!");
    }

    public void viajar()
    {
        Console.WriteLine("Pegando a estrada na Harley-Davidson!");
    }

    public void customizar()
    {
        Console.WriteLine("Moto customizada com novos acessórios!");
    }
}