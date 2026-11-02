using System.Runtime.InteropServices;

namespace tabuleiro
{
    class Tabuleiro
    {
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
    }
}