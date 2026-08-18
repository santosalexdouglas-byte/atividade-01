public class Bola
{
    private string _cor;
    private string _marca;
    private double _tamanho;

    public Bola(string cor, string marca, double tamanho)
    {
        _cor = cor;
        _marca = marca;
        _tamanho = tamanho;
    }

    public string getCor()
    {
        return _cor;
    }

    public void setCor(string cor)
    {
        this._cor = cor;
    }

    public string getMarca()
    {
        return _marca;
    }

    public void setMarca(string marca)
    {
        this._marca = marca;
    }

    public double getTamanho()
    {
        return _tamanho;
    }

    public void setTamanho(double tamanho)
    {
        this._tamanho = tamanho;
    }

}