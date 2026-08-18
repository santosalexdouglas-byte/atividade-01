public class Garrafa
{
    private string _material;
    private int _capacidadeMl;
    private string _cor;

    public Garrafa(string material, int capacidadeMl, string cor)
    {
        _material = material;
        _capacidadeMl = capacidadeMl;
        _cor = cor;
    }

    public string getMaterial() { return _material; }

    public void setMaterial(string material)
    {
        this._material = material;
    }

    public int getCapacidadeMl() { return _capacidadeMl; }

    public void setCapacidadeMl(int capacidadeMl)
    {
        this._capacidadeMl = capacidadeMl;
    }

    public string getCor() { return _cor; }

    public void setCor(string cor)
    {
        this._cor = cor;
    }

    public void encher()
    {
        Console.WriteLine("Garrafa cheia de líquido!");
    }

    public void beber()
    {
        Console.WriteLine("Saindo um gole da garrafa...");
    }

    public void tampar()
    {
        Console.WriteLine("Garrafa tampada e vedada com sucesso!");
    }
}
