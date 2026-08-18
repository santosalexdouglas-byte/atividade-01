public class Extintor
{
    private string _tipoAgente; // ex: Água, Pó Químico, CO2
    private double _capacidadeKg; // ex: 4.0, 6.0
    private string _classeFogo; // ex: A, B, C, ABC

    public Extintor(string tipoAgente, double capacidadeKg, string classeFogo)
    {
        _tipoAgente = tipoAgente;
        _capacidadeKg = capacidadeKg;
        _classeFogo = classeFogo;
    }

    public string getTipoAgente() { return _tipoAgente; }

    public void setTipoAgente(string tipoAgente)
    {
        this._tipoAgente = tipoAgente;
    }

    public double getCapacidadeKg() { return _capacidadeKg; }

    public void setCapacidadeKg(double capacidadeKg)
    {
        this._capacidadeKg = capacidadeKg;
    }

    public string getClasseFogo() { return _classeFogo; }

    public void setClasseFogo(string classeFogo)
    {
        this._classeFogo = classeFogo;
    }

    public void usar()
    {
        Console.WriteLine("Pino puxado e agente extintor disparado!");
    }

    public void checarManometro()
    {
        Console.WriteLine("Pressão verificada no manômetro: OK!");
    }

    public void recarregar()
    {
        Console.WriteLine("Extintor enviado para recarga anual!");
    }
}
