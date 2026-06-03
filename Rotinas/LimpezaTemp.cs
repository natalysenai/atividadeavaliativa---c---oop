using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using atividadeavaliativa___c____oop.Classesbase;
using atividadeavaliativa___c____oop.Utilitarios;

namespace atividadeavaliativa___c____oop.Rotinas
{
    public class LimpezaTemp : RotinaBase
    {
        private int quantidadeArquivos;

        private GerenciadorLogs log;

        public LimpezaTemp(GerenciadorLogs log)
            : base("Limpeza de Temporários")
        {
            this.log = log;
        }

        public override void Executar()
        {
            ExibirCabecalho();

            Random random = new Random();

            quantidadeArquivos = random.Next(50, 300);

            Console.WriteLine($"Arquivos removidos: {quantidadeArquivos}");

            log.AdicionarLog($"Limpeza executada. {quantidadeArquivos} arquivos removidos.");
        }
    }
}