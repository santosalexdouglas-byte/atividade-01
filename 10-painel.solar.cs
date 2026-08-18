public class PainelSolar
{
    private string _tipoCelula;
    private string _marca;
    private int _potenciaWatts;

    public PainelSolar(string tipoCelula, string marca, int potenciaWatts)
    {
        _tipoCelula = tipoCelula;
        _marca = marca;
        _potenciaWatts = potenciaWatts;
    }

    public string getTipoCelula() { return _tipoCelula; }

    public void setTipoCelula(string tipoCelula)
    {
        this._tipoCelula = tipoCelula;
    }

    public string getMarca() { return _marca; }

    public void setMarca(string marca)
    {
        this._marca = marca;
    }

    public int getPotenciaWatts() { return _potenciaWatts; }

    public void setPotenciaWatts(int potenciaWatts)
    {
        this._potenciaWatts = potenciaWatts;
    }

    public void gerarEnergia()
    {
        Console.WriteLine("Convertendo luz solar em energia elétrica!");
    }

    public void limparSuperficie()
    {
        Console.WriteLine("Vidro do painel solar limpo para máxima eficiência!");
    }

    public void monocristalino()
    {
        Console.WriteLine("O painel é do tipo Monocristalino de alta eficiência!");
    }
}
