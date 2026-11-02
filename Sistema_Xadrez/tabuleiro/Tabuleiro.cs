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

        public void colocarPeca(Peca p, Posicao pos)
        {
            pecas[pos.linha, pos.coluna] = p; // jogando a peca na coordenada dentro da matriz de pecas
            p.posicao = pos;
        }
    }
}