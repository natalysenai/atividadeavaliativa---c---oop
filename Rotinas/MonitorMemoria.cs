using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using atividadeavaliativa___c____oop.Classesbase;
using atividadeavaliativa___c____oop.Utilitarios;

namespace atividadeavaliativa___c____oop.Rotinas
{
    public class MonitorMemoria : RotinaBase
    {
        private double usoMemoria;

        private GerenciadorLogs log;

        public MonitorMemoria(GerenciadorLogs log)
            : base("Monitor de Memória")
        {
            this.log = log;
        }

        public override void Executar()
        {
            ExibirCabecalho();

            Random random = new Random();

            usoMemoria = random.Next(20, 100);

            Console.WriteLine($"Uso de memória: {usoMemoria}%");

            if (usoMemoria > 80)
            {
                Console.WriteLine("ALERTA: Memória elevada!");
            }

            log.AdicionarLog($"Memória monitorada: {usoMemoria}%");
        }
    }
}