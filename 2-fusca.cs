public class Fusca
{
    private int _anoFabricacao;
    private string _cor;
    private string _tipoMotor;

    public Fusca(int anoFabricacao, string cor, string tipoMotor)
    {
        _anoFabricacao = anoFabricacao;
        _cor = cor;
        _tipoMotor = tipoMotor;
    }

    public int getAnoFabricacao() { return _anoFabricacao; }

    public void setAnoFabricacao(int anoFabricacao)
    {
        this._anoFabricacao = anoFabricacao;
    }

    public string getCor() { return _cor; }

    public void setCor(string cor)
    {
        this._cor = cor;
    }

    public string getTipoMotor() { return _tipoMotor; }

    public void setTipoMotor(string tipoMotor)
    {
        this._tipoMotor = tipoMotor;
    }

    public void darPartida()
    {
        Console.WriteLine("Motor Boxer refrigerado a ar ligado!");
    }

    public void buzinar()
    {
        Console.WriteLine("Fim-fim!");
    }

    public void abrirCapoDianteiro()
    {
        Console.WriteLine("Porta-malas dianteiro aberto!");
    }
}