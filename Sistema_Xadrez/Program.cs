using xadrez;
using tabuleiro;
using System;
using System.Linq.Expressions;
namespace Sistema_Xadrez
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            try
            {
                // 1a camada) tabuleiro: elementos básicos do tabuleiro
                // (peças, cor das peças, operações básicas)

                // 2a camada) jogo de xadres: regras do jogo

                // 3a camada) aplicação: interação com o usuário
                // no modo console e executar o jogo

                Tabuleiro tab = new Tabuleiro(8, 8);

                tab.colocarPeca(new Torre(tab, Cor.Preta), new Posicao(0, 0));
                tab.colocarPeca(new Torre(tab, Cor.Preta), new Posicao(1, 3));
                tab.colocarPeca(new Rei(tab, Cor.Preta), new Posicao(2, 4));

                Tela.imprimirTabuleiro(tab);
                
            }
            catch (TabuleiroException e)
            {
                Console.WriteLine(e.Message);
            }
            */

            PosicaoXadrez pos = new PosicaoXadrez('c', 7);
            Console.WriteLine(pos);

            Console.WriteLine(pos.toPosicao());
            Console.ReadLine();
        }
    }
}