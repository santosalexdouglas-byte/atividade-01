public class Yoru
{
    private string _cor;
    private string _nome;
    private string _tipo;

    public Yoru(string cor, string nome, string tipo)
    {
        _cor = cor;
        _nome = nome;
        _tipo = tipo;
    }

    public string getCor()
    {
        return _cor;
    }

    public void setCor(string cor)
    {
        this._cor = cor;
    }

    public string getNome()
    {
        return _nome;
    }

    public void setNome(string nome)
    {
        this._nome = nome;
    }

    public string getTipo()
    {
        return _tipo;
    }

    public void setTipo(string tipo)
    {
        this._tipo = tipo;
    }
    
}