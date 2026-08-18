/*
TV tv1 = new TV("preta", "retangular", 15 );

Console.WriteLine(tv1.getCor());

*/

using System;

namespace SistemaCompleto
{
    // 1. IMPRESSORA 3D
    public class Impressora3D
    {
        private string _modelo;
        private string _tecnologia;
        private int _volumeImpressao;

        public Impressora3D(string modelo, string tecnologia, int volumeImpressao)
        {
            _modelo = modelo;
            _tecnologia = tecnologia;
            _volumeImpressao = volumeImpressao;
        }

        public string getModelo() { return _modelo; }
        public void setModelo(string modelo) { this._modelo = modelo; }

        public string getTecnologia() { return _tecnologia; }
        public void setTecnologia(string tecnologia) { this._tecnologia = tecnologia; }

        public int getVolumeImpressao() { return _volumeImpressao; }
        public void setVolumeImpressao(int volumeImpressao) { this._volumeImpressao = volumeImpressao; }

        public void imprimir() { Console.WriteLine("Imprimindo objeto 3D..."); }
        public void calibrar() { Console.WriteLine("Mesa de impressão calibrada!"); }
        public void trocarFilamento() { Console.WriteLine("Filamento trocado com sucesso!"); }
    }

    // 2. MOTO HARLEY-DAVIDSON
    public class MotoHarleyDavidson
    {
        private string _modelo;
        private string _cor;
        private int _cilindrada;

        public MotoHarleyDavidson(string modelo, string cor, int cilindrada)
        {
            _modelo = modelo;
            _cor = cor;
            _cilindrada = cilindrada;
        }

        public string getModelo() { return _modelo; }
        public void setModelo(string modelo) { this._modelo = modelo; }

        public string getCor() { return _cor; }
        public void setCor(string cor) { this._cor = cor; }

        public int getCilindrada() { return _cilindrada; }
        public void setCilindrada(int cilindrada) { this._cilindrada = cilindrada; }

        public void acelerar() { Console.WriteLine("Acelerando e ouvindo o ronco do motor V-Twin!"); }
        public void viajar() { Console.WriteLine("Pegando a estrada na Harley-Davidson!"); }
        public void customizar() { Console.WriteLine("Moto customizada com novos acessórios!"); }
    }

    // 3. FUSCA
    public class Fusca
    {
        private string _cor;
        private string _tipoMotor;
        private int _anoFabricacao;

        public Fusca(string cor, string tipoMotor, int anoFabricacao)
        {
            _cor = cor;
            _tipoMotor = tipoMotor;
            _anoFabricacao = anoFabricacao;
        }

        public string getCor() { return _cor; }
        public void setCor(string cor) { this._cor = cor; }

        public string getTipoMotor() { return _tipoMotor; }
        public void setTipoMotor(string tipoMotor) { this._tipoMotor = tipoMotor; }

        public int getAnoFabricacao() { return _anoFabricacao; }
        public void setAnoFabricacao(int anoFabricacao) { this._anoFabricacao = anoFabricacao; }

        public void darPartida() { Console.WriteLine("Motor Boxer refrigerado a ar ligado!"); }
        public void buzinar() { Console.WriteLine("Fim-fim!"); }
        public void abrirCapoDianteiro() { Console.WriteLine("Porta-malas dianteiro aberto!"); }
    }

    // 4. EXTINTOR
    public class Extintor
    {
        private string _tipoAgente;
        private string _classeFogo;
        private int _capacidadeKg;

        public Extintor(string tipoAgente, string classeFogo, int capacidadeKg)
        {
            _tipoAgente = tipoAgente;
            _classeFogo = classeFogo;
            _capacidadeKg = capacidadeKg;
        }

        public string getTipoAgente() { return _tipoAgente; }
        public void setTipoAgente(string tipoAgente) { this._tipoAgente = tipoAgente; }

        public string getClasseFogo() { return _classeFogo; }
        public void setClasseFogo(string classeFogo) { this._classeFogo = classeFogo; }

        public int getCapacidadeKg() { return _capacidadeKg; }
        public void setCapacidadeKg(int capacidadeKg) { this._capacidadeKg = capacidadeKg; }

        public void usar() { Console.WriteLine("Pino puxado e agente extintor disparado!"); }
        public void checarManometro() { Console.WriteLine("Pressão verificada no manômetro: OK!"); }
        public void recarregar() { Console.WriteLine("Extintor enviado para recarga!"); }
    }

    // 5. VIOLÃO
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
        public void setTipoCorda(string tipoCorda) { this._tipoCorda = tipoCorda; }

        public string getMadeira() { return _madeira; }
        public void setMadeira(string madeira) { this._madeira = madeira; }

        public int getQtdCordas() { return _qtdCordas; }
        public void setQtdCordas(int qtdCordas) { this._qtdCordas = qtdCordas; }

        public void tocar() { Console.WriteLine("Tocando uma melodia no violão..."); }
        public void afinar() { Console.WriteLine("Cordas afinadas no tom correto!"); }
        public void trocarCordas() { Console.WriteLine("Jogo de cordas trocado com sucesso!"); }
    }

    // 6. CHAVE DE FENDA
    public class ChaveDeFenda
    {
        private string _cor;
        private string _tipoPonta;
        private string _tamanho;

        public ChaveDeFenda(string cor, string tipoPonta, string tamanho)
        {
            _cor = cor;
            _tipoPonta = tipoPonta;
            _tamanho = tamanho;
        }

        public string getCor() { return _cor; }
        public void setCor(string cor) { this._cor = cor; }

        public string getTipoPonta() { return _tipoPonta; }
        public void setTipoPonta(string tipoPonta) { this._tipoPonta = tipoPonta; }

        public string getTamanho() { return _tamanho; }
        public void setTamanho(string tamanho) { this._tamanho = tamanho; }

        public void apertar() { Console.WriteLine("Apertando parafuso!"); }
        public void afrouxar() { Console.WriteLine("Afrouxando parafuso!"); }
        public void phillips() { Console.WriteLine("A chave de fenda é do tipo cruzada (Phillips)!"); }
    }

    // 7. PAINEL ELÉTRICO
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
        public void setTensao(string tensao) { this._tensao = tensao; }

        public string getMaterial() { return _material; }
        public void setMaterial(string material) { this._material = material; }

        public int getQtdDisjuntores() { return _qtdDisjuntores; }
        public void setQtdDisjuntores(int qtdDisjuntores) { this._qtdDisjuntores = qtdDisjuntores; }

        public void ligarGeral() { Console.WriteLine("Painel elétrico energizado com sucesso!"); }
        public void desligarGeral() { Console.WriteLine("Disjuntor geral desligado por segurança!"); }
        public void trifasico() { Console.WriteLine("O painel é trifásico!"); }
    }

    // 8. PAINEL SOLAR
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
        public void setTipoCelula(string tipoCelula) { this._tipoCelula = tipoCelula; }

        public string getMarca() { return _marca; }
        public void setMarca(string marca) { this._marca = marca; }

        public int getPotenciaWatts() { return _potenciaWatts; }
        public void setPotenciaWatts(int potenciaWatts) { this._potenciaWatts = potenciaWatts; }

        public void gerarEnergia() { Console.WriteLine("Convertendo luz solar em energia elétrica!"); }
        public void limparSuperficie() { Console.WriteLine("Vidro do painel solar limpo para máxima eficiência!"); }
        public void monocristalino() { Console.WriteLine("O painel é do tipo Monocristalino de alta eficiência!"); }
    }

    // 9. BOLA
    public class Bola
    {
        private string _esporte;
        private string _cor;
        private int _tamanho;

        public Bola(string esporte, string cor, int tamanho)
        {
            _esporte = esporte;
            _cor = cor;
            _tamanho = tamanho;
        }

        public string getEsporte() { return _esporte; }
        public void setEsporte(string esporte) { this._esporte = esporte; }

        public string getCor() { return _cor; }
        public void setCor(string cor) { this._cor = cor; }

        public int getTamanho() { return _tamanho; }
        public void setTamanho(int tamanho) { this._tamanho = tamanho; }

        public void quicar() { Console.WriteLine("A bola está quicando!"); }
        public void chutar() { Console.WriteLine("A bola foi chutada longe!"); }
        public void inflar() { Console.WriteLine("A bola foi inflada com a pressão correta!"); }
    }

    // 10. COBRA
    public class Cobra
    {
        private string _especie;
        private string _cor;
        private int _comprimentoCm;

        public Cobra(string especie, string cor, int comprimentoCm)
        {
            _especie = especie;
            _cor = cor;
            _comprimentoCm = comprimentoCm;
        }

        public string getEspecie() { return _especie; }
        public void setEspecie(string especie) { this._especie = especie; }

        public string getCor() { return _cor; }
        public void setCor(string cor) { this._cor = cor; }

        public int getComprimentoCm() { return _comprimentoCm; }
        public void setComprimentoCm(int comprimentoCm) { this._comprimentoCm = comprimentoCm; }

        public void rastejar() { Console.WriteLine("A cobra está rastejando silenciosamente..."); }
        public void bote() { Console.WriteLine("A cobra deu um bote rápido!"); }
        public void trocardePele() { Console.WriteLine("A cobra trocou de pele com sucesso!"); }
    }

    // 11. COMPUTADOR
    public class Computador
    {
        private string _processador;
        private string _placaDeVideo;
        private int _memoriaRamGb;

        public Computador(string processador, string placaDeVideo, int memoriaRamGb)
        {
            _processador = processador;
            _placaDeVideo = placaDeVideo;
            _memoriaRamGb = memoriaRamGb;
        }

        public string getProcessador() { return _processador; }
        public void setProcessador(string processador) { this._processador = processador; }

        public string getPlacaDeVideo() { return _placaDeVideo; }
        public void setPlacaDeVideo(string placaDeVideo) { this._placaDeVideo = placaDeVideo; }

        public int getMemoriaRamGb() { return _memoriaRamGb; }
        public void setMemoriaRamGb(int memoriaRamGb) { this._memoriaRamGb = memoriaRamGb; }

        public void ligar() { Console.WriteLine("Computador iniciando o sistema operacional..."); }
        public void executarPrograma() { Console.WriteLine("Executando o programa no computador!"); }
        public void desligar() { Console.WriteLine("Computador desligado com segurança!"); }
    }

    // 12. ESMALTE
    public class Esmalte
    {
        private string _cor;
        private string _marca;
        private int _volumeMl;

        public Esmalte(string cor, string marca, int volumeMl)
        {
            _cor = cor;
            _marca = marca;
            _volumeMl = volumeMl;
        }

        public string getCor() { return _cor; }
        public void setCor(string cor) { this._cor = cor; }

        public string getMarca() { return _marca; }
        public void setMarca(string marca) { this._marca = marca; }

        public int getVolumeMl() { return _volumeMl; }
        public void setVolumeMl(int volumeMl) { this._volumeMl = volumeMl; }

        public void pintarUnhas() { Console.WriteLine("Pintando as unhas com o esmalte!"); }
        public void agitar() { Console.WriteLine("Agitando o frasco de esmalte antes de usar..."); }
        public void secar() { Console.WriteLine("O esmalte secou com acabamento brilhante!"); }
    }

    // 13. ESPADA
    public class Espada
    {
        private string _tipoLamina;
        private string _material;
        private int _comprimentoCm;

        public Espada(string tipoLamina, string material, int comprimentoCm)
        {
            _tipoLamina = tipoLamina;
            _material = material;
            _comprimentoCm = comprimentoCm;
        }

        public string getTipoLamina() { return _tipoLamina; }
        public void setTipoLamina(string tipoLamina) { this._tipoLamina = tipoLamina; }

        public string getMaterial() { return _material; }
        public void setMaterial(string material) { this._material = material; }

        public int getComprimentoCm() { return _comprimentoCm; }
        public void setComprimentoCm(int comprimentoCm) { this._comprimentoCm = comprimentoCm; }

        public void golpear() { Console.WriteLine("Golpeando com a espada!"); }
        public void afiar() { Console.WriteLine("Afiando a lâmina até ficar extremamente cortante!"); }
        public void bainha() { Console.WriteLine("Guardando a espada na bainha!"); }
    }

    // EXECUÇÃO DO PROGRAMA
    public class Program
    {
        public static void Main(string[] args)
        {
            Impressora3D imp = new Impressora3D("Ender 3", "FDM", 300);
            imp.calibrar();
            imp.imprimir();

            MotoHarleyDavidson hd = new MotoHarleyDavidson("Fat Boy", "Preta", 1868);
            hd.acelerar();

            Fusca fusca = new Fusca("Azul", "1300", 1975);
            fusca.darPartida();

            Extintor ext = new Extintor("Pó Químico", "ABC", 6);
            ext.usar();

            Violao violao = new Violao("Aço", "Mogno", 6);
            violao.tocar();

            ChaveDeFenda chave = new ChaveDeFenda("Amarelo", "Phillips", "6mm");
            chave.apertar();

            PainelEletrico painelE = new PainelEletrico("220V", "Aço Inox", 12);
            painelE.ligarGeral();

            PainelSolar painelS = new PainelSolar("Monocristalino", "Canadian Solar", 550);
            painelS.gerarEnergia();

            Bola bola = new Bola("Futebol", "Branca e Preta", 5);
            bola.chutar();

            Cobra cobra = new Cobra("Cascavel", "Marrom", 150);
            cobra.bote();

            Computador pc = new Computador("Intel Core i7", "NVIDIA RTX 4060", 32);
            pc.ligar();

            Esmalte esmalte = new Esmalte("Vermelho", "Risqué", 8);
            esmalte.pintarUnhas();

            Espada espada = new Espada("Katana", "Aço Dobrado", 100);
            espada.golpear();
        }
    }
}