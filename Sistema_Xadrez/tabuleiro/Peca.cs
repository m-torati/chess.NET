namespace tabuleiro
{
    class Peca
    {
        public Posicao posicao { get; set; }
        public Cor cor { get; protected set; } // alterada por ela mesmo e pelas suas subclasses
        public int qtdMovimentos { get; protected set; } // alterada por ela mesmo e pelas suas subclasses
        public Tabuleiro tab { get; protected set; } // alterada por ela mesmo e pelas suas subclasses

        public Peca(Posicao posicao, Tabuleiro tab, Cor cor)
        {
            this.posicao = posicao;
            this.tab = tab;
            this.cor = cor;
            this.qtdMovimentos = 0; // zero movimentos no começo
        }
    }
}
