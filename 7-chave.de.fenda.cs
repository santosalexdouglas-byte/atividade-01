public class ChaveDeFenda
{
    private string _tipoPonta;
    private double _tamanhoMm;  
    private string _materialCabo;

    public ChaveDeFenda(string tipoPonta, double tamanhoMm, string materialCabo)
    {
        _tipoPonta = tipoPonta;
        _tamanhoMm = tamanhoMm;
        _materialCabo = materialCabo;
    }

    public string getTipoPonta() { return _tipoPonta; }

    public void setTipoPonta(string tipoPonta)
    {
        this._tipoPonta = tipoPonta;
    }

    public double getTamanhoMm() { return _tamanhoMm; }

    public void setTamanhoMm(double tamanhoMm)
    {
        this._tamanhoMm = tamanhoMm;
    }

    public string getMaterialCabo() { return _materialCabo; }

    public void setMaterialCabo(string materialCabo)
    {
        this._materialCabo = materialCabo;
    }

    public void apertarParafuso()
    {
        Console.WriteLine("Apertando o parafuso no sentido horário...");
    }

    public void afrouxarParafuso()
    {
        Console.WriteLine("Afrouxando o parafuso no sentido anti-horário...");
    }

    public void imantarPonta()
    {
        Console.WriteLine("Ponta da chave imantada para segurar parafusos!");
    }
}
