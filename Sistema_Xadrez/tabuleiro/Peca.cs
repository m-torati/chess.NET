namespace tabuleiro
{
    abstract class Peca
    {
        // camada tabuleiro

        public Posicao posicao { get; set; }
        public Cor cor { get; protected set; } // alterada por ela mesmo e pelas suas subclasses
        public int qtdMovimentos { get; protected set; } // alterada por ela mesmo e pelas suas subclasses
        public Tabuleiro tab { get; protected set; } // alterada por ela mesmo e pelas suas subclasses

        public Peca(Tabuleiro tab, Cor cor)
        {
            this.posicao = null;
            this.tab = tab;
            this.cor = cor;
            this.qtdMovimentos = 0; // zero movimentos no começo
        }

        protected bool podeMover(Posicao pos)
        {
            Peca p = tab.peca(pos);
            return p == null || p.cor != cor;
        }

        public void incrementarMovimentos() { qtdMovimentos++; }

        public void decrementarMovimentos() { qtdMovimentos--; }

        public abstract string sigla(); // onde será a sigla de cada peca no tabuleiro

        public override string ToString() => sigla();

        public bool movimentoPossivel(Posicao pos) => movimentosPossiveis()[pos.linha, pos.coluna];

        public bool existeMovimentosPossiveis()
        {
            bool[,] mat = movimentosPossiveis();
            for(int i = 0; i<tab.linhas; i++) {
                for(int j = 0; j<tab.colunas;j++) {
                    if (mat[i, j])
                        return true;
                }
            }
            return false;
        }

        public abstract bool[,] movimentosPossiveis(); 
        // operacao que toda peca terá
        // definindo aonde elas poderao se locomover
    }
}