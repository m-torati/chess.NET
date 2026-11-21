using System.Runtime.InteropServices;

namespace tabuleiro
{
    class Tabuleiro
    {
        // camada tabuleiro

        public int linhas { get; set; }
        public int colunas { get; set; }
        private Peca[,] pecas;

        public Tabuleiro(int linhas, int colunas)
        {
            this.linhas = linhas;
            this.colunas = colunas;
            pecas = new Peca[linhas, colunas]; // reserva o espaço do tabuleiro na memória
        }

        public Peca peca(int linha, int coluna) => pecas[linha, coluna];

        public Peca peca(Posicao pos) => pecas[pos.linha, pos.coluna];

        public bool existePeca(Posicao pos)
        {
            validarPosicao(pos);
            return peca(pos) != null;
        }

        public void colocarPeca(Peca p, Posicao pos)
        {
            if (existePeca(pos))
                throw new TabuleiroException("Já existe uma peça nessa posição");
            pecas[pos.linha, pos.coluna] = p; // jogando a peca na coordenada dentro da matriz de pecas
            p.posicao = pos;
        }


        public Peca retirarPeca(Posicao pos)
        {
            if (peca(pos) == null)
                return null;

            Peca auxiliar = peca(pos);
            auxiliar.posicao = null;
            pecas[pos.linha, pos.coluna] = null;
            return auxiliar;
        }

        public bool posicaoValida(Posicao pos)
        {
            if (pos.linha < 0 || pos.linha >= linhas || pos.coluna < 0 || pos.coluna >= colunas)
                return false;

            return true;
        }

        public void validarPosicao(Posicao pos)
        {
            if (!posicaoValida(pos))
                throw new TabuleiroException("Posição inválida");
        }
    }
}