public class Violao
{
    private string _tipoCorda;
    private string _madeira;    
    private int _qtdCordas;    

    public Violao(string tipoCorda, string madeira, int qtdCordas)
    {
        _tipoCorda = tipoCorda;
        _madeira = madeira;
        _qtdCordas = qtdCordas;
    }

    public string getTipoCorda() { return _tipoCorda; }

    public void setTipoCorda(string tipoCorda)
    {
        this._tipoCorda = tipoCorda;
    }

    public string getMadeira() { return _madeira; }

    public void setMadeira(string madeira)
    {
        this._madeira = madeira;
    }

    public int getQtdCordas() { return _qtdCordas; }

    public void setQtdCordas(int qtdCordas)
    {
        this._qtdCordas = qtdCordas;
    }

    public void tocar()
    {
        Console.WriteLine("Tocando uma melodia no violão...");
    }

    public void afinar()
    {
        Console.WriteLine("Cordas afinadas no tom correto!");
    }

    public void trocarCordas()
    {
        Console.WriteLine("Jogo de cordas trocado com sucesso!");
    }
}