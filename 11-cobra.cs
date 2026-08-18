public class Cobra
{
    private string _especie;
    private string _cor;
    private int _comprimentoCm;

    public Cobra(string especie, string cor, int comprimentoCm)
    {
        _especie = especie;
        _cor = cor;
        _comprimentoCm = comprimentoCm;
    }

    public string getEspecie() { return _especie; }

    public void setEspecie(string especie)
    {
        this._especie = especie;
    }

    public string getCor() { return _cor; }

    public void setCor(string cor)
    {
        this._cor = cor;
    }

    public int getComprimentoCm() { return _comprimentoCm; }

    public void setComprimentoCm(int comprimentoCm)
    {
        this._comprimentoCm = comprimentoCm;
    }

    public void rastejar()
    {
        Console.WriteLine("A cobra está rastejando silenciosamente...");
    }

    public void bote()
    {
        Console.WriteLine("A cobra deu um bote rápido!");
    }

    public void trocardePele()
    {
        Console.WriteLine("A cobra trocou de pele com sucesso!");
    }
}