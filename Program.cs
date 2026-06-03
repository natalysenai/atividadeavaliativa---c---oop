using atividadeavaliativa___c____oop.Interfaces;
using atividadeavaliativa___c____oop.Rotinas;
using atividadeavaliativa___c____oop.Utilitarios;

GerenciadorLogs log = new GerenciadorLogs();

LimpezaTemp limpeza = new LimpezaTemp(log);
MonitorMemoria memoria = new MonitorMemoria(log);
BackupRotina backup = new BackupRotina(log);
OrganizadorArquivos organizador = new OrganizadorArquivos(log);
DiagnosticoSistema diagnostico = new DiagnosticoSistema(log);

List<IRotina> rotinas = new List<IRotina>()
{
    limpeza,
    memoria,
    backup,
    organizador,
    diagnostico
};

int opcao = -1;

while (opcao != 0)
{
    Console.WriteLine("\n===== MENU =====");
    Console.WriteLine("1 - Executar Limpeza");
    Console.WriteLine("2 - Monitorar Memória");
    Console.WriteLine("3 - Fazer Backup");
    Console.WriteLine("4 - Organizar Arquivos");
    Console.WriteLine("5 - Diagnóstico");
    Console.WriteLine("6 - Executar Todas");
    Console.WriteLine("7 - Mostrar Logs");
    Console.WriteLine("0 - Sair");

    try
    {
        opcao = int.Parse(Console.ReadLine());

        switch (opcao)
        {
            case 1:
                limpeza.Executar();
                break;

            case 2:
                memoria.Executar();
                break;

            case 3:
                backup.Executar();
                break;

            case 4:
                organizador.Executar();
                break;

            case 5:
                diagnostico.Executar();
                break;

            case 6:

                foreach (IRotina rotina in rotinas)
                {
                    rotina.Executar();
                }

                break;

            case 7:
                log.MostrarLogs();
                break;

            case 0:
                Console.WriteLine("Encerrando...");
                break;

            default:
                Console.WriteLine("Opção inválida.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
}