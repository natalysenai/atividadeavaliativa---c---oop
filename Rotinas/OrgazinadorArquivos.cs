using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using atividadeavaliativa___c____oop.Classesbase;
using atividadeavaliativa___c____oop.Utilitarios;

namespace atividadeavaliativa___c____oop.Rotinas
{
    public class OrganizadorArquivos : RotinaBase
    {
        private GerenciadorLogs log;

        public OrganizadorArquivos(GerenciadorLogs log)
            : base("Organizador de Arquivos")
        {
            this.log = log;
        }

        public override void Executar()
        {
            ExibirCabecalho();

            Console.WriteLine("Imagens organizadas.");
            Console.WriteLine("Vídeos organizados.");
            Console.WriteLine("Documentos organizados.");

            log.AdicionarLog("Arquivos organizados.");
        }
    }
}