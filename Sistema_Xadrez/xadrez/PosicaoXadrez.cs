using tabuleiro;
namespace xadrez
{
    class PosicaoXadrez
    {
        // posicoes do tabuleiro

        public char coluna { get; set; }
        public int linha { get; set; }

        public PosicaoXadrez(char coluna, int linha)
        {
            this.coluna = coluna;
            this.linha = linha;
        }

        // converte as posicoes do tabuleiro de xadrez para as posicoes de uma matriz
        public Posicao toPosicao() => new Posicao(8 - linha, coluna - 'a');

        public override string ToString() => "" + coluna + linha;


    }
}