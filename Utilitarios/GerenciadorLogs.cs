using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace atividadeavaliativa___c____oop.Utilitarios
{
    public class GerenciadorLogs
    {
        private List<string> logs = new List<string>();
        public void AdicionarLog(string mensagem)
        {
            string log = $"{DateTime.Now} - {mensagem}";
            logs.Add(log);
            File.AppendAllText("logs.txt", log + Environment.NewLine);
        }
        public void MostrarLogs()
        {
            Console.WriteLine("\n===== LOGS =====");
            foreach (string log in logs)
            {
                Console.WriteLine(log);
            }
        }
    }
}