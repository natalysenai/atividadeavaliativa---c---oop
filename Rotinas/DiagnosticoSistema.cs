using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using atividadeavaliativa___c____oop.Classesbase;
using atividadeavaliativa___c____oop.Utilitarios;

namespace atividadeavaliativa___c____oop.Rotinas
{
    public class DiagnosticoSistema : RotinaBase
    {
        private GerenciadorLogs log;

        public DiagnosticoSistema(GerenciadorLogs log)
            : base("Diagnóstico do Sistema")
        {
            this.log = log;
        }

        public override void Executar()
        {
            ExibirCabecalho();

            Console.WriteLine($"Máquina: {Environment.MachineName}");
            Console.WriteLine($"Usuário: {Environment.UserName}");
            Console.WriteLine($"Sistema: {Environment.OSVersion}");
            Console.WriteLine($"Data/Hora: {DateTime.Now}");

            log.AdicionarLog("Diagnóstico executado.");
        }
    }
}