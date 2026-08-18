public class Impressora3D
{
    private string _modelo;
    private string _tecnologia;
    private double _volumeImpressao;

    public Impressora3D(string modelo, string tecnologia, double volumeImpressao)
    {
        _modelo = modelo;
        _tecnologia = tecnologia;
        _volumeImpressao = volumeImpressao;
    }

    public string getModelo() { return _modelo; }

    public void setModelo(string modelo)
    {
        this._modelo = modelo;
    }

    public string getTecnologia() { return _tecnologia; }

    public void setTecnologia(string tecnologia)
    {
        this._tecnologia = tecnologia;
    }

    public double getVolumeImpressao() { return _volumeImpressao; }

    public void setVolumeImpressao(double volumeImpressao)
    {
        this._volumeImpressao = volumeImpressao;
    }

    public void imprimir()
    {
        Console.WriteLine("Imprimindo objeto 3D...");
    }

    public void calibrar()
    {
        Console.WriteLine("Mesa de impressão calibrada!");
    }

    public void trocarFilamento()
    {
        Console.WriteLine("Filamento/resina trocado com sucesso!");
    }
}