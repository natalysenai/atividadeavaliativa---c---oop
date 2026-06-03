using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using atividadeavaliativa___c____oop.Classesbase;
using atividadeavaliativa___c____oop.Utilitarios;

namespace atividadeavaliativa___c____oop.Rotinas
{
    public class BackupRotina : RotinaBase
    {
        private string origem;
        private string destino;

        private GerenciadorLogs log;

        public BackupRotina(GerenciadorLogs log)
            : base("Backup Automático")
        {
            this.log = log;
        }

        public override void Executar()
        {
            ExibirCabecalho();

            Console.Write("Pasta origem: ");
            origem = Console.ReadLine();

            Console.Write("Pasta destino: ");
            destino = Console.ReadLine();

            Console.WriteLine("Backup realizado com sucesso.");

            log.AdicionarLog($"Backup de {origem} para {destino}");
        }
    }
}