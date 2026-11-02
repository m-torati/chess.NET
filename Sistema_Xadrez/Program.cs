using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tabuleiro;

namespace Sistema_Xadrez
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1a camada) tabuleiro: elementos básicos do tabuleiro
            // (peças, cor das peças, operações básicas)

            // 2a camada) jogo de xadres: regras do jogo

            // 3a camada) aplicação: interação com o usuário
            // no modo console e executar o jogo

            Tabuleiro tab = new Tabuleiro(8, 8);
            Tela.imprimirTabuleiro(tab);
            Console.ReadLine();

        }
    }
}