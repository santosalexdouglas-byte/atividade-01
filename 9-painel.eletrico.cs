public class PainelEletrico
{
    private string _tensao;
    private string _material;
    private int _qtdDisjuntores;

    public PainelEletrico(string tensao, string material, int qtdDisjuntores)
    {
        _tensao = tensao;
        _material = material;
        _qtdDisjuntores = qtdDisjuntores;
    }

    public string getTensao() { return _tensao; }

    public void setTensao(string tensao)
    {
        this._tensao = tensao;
    }

    public string getMaterial() { return _material; }

    public void setMaterial(string material)
    {
        this._material = material;
    }

    public int getQtdDisjuntores() { return _qtdDisjuntores; }

    public void setQtdDisjuntores(int qtdDisjuntores)
    {
        this._qtdDisjuntores = qtdDisjuntores;
    }

    public void ligarGeral()
    {
        Console.WriteLine("Painel elétrico energizado com sucesso!");
    }

    public void desligarGeral()
    {
        Console.WriteLine("Disjuntor geral desligado por segurança!");
    }

    public void trifasico()
    {
        Console.WriteLine("O painel é trifásico!");
    }
}
