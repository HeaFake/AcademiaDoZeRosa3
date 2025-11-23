//Erica Cristina Silva Chagas

using AcademiaDoZe.Application.DependencyInjection;
using AcademiaDoZe.Application.Enums;
using AcademiaDoZe.Presentation.AppMaui.Message;
using CommunityToolkit.Mvvm.Messaging;
namespace AcademiaDoZe.Presentation.AppMaui.Configuration
{
    /* ConfigurationHelper - config inicial a partir das Preferences - recarga autom�tica via Messenger */
    public static class ConfigurationHelper
    {
        public static void ConfigureServices(IServiceCollection services)
        {
            // l� as prefer�ncias do banco de dados

            var (connectionString, databaseType) = ReadDbPreferences();
            var repoConfig = new RepositoryConfig { ConnectionString = connectionString, DatabaseType = databaseType };

            services.AddSingleton(repoConfig);
            services.AddApplicationServices();
            // Assina a mensagem e aplica as mudan�as autom�tica
            WeakReferenceMessenger.Default.Register<RepositoryConfig, BancoPreferencesUpdatedMessage>(
            // recipient � o RepositoryConfig singleton
            recipient: repoConfig, handler: static (recipient, message) =>
            {
                // aplica as novas configura��es

                var (connectionString, databaseType) = ReadDbPreferences();

                recipient.ConnectionString = connectionString;
                recipient.DatabaseType = databaseType;
            });
        }
        private static (string ConnectionString, EAppDatabaseType DatabaseType) ReadDbPreferences()
        {
            // dados conex�o

          
            string dbServer = Preferences.Get("Servidor", "localhost,1433"); // "172.24.32.1"
            string dbDatabase = Preferences.Get("Banco", "db_academia_do_ze"); // "db_academia_do_ze"
            string dbUser = Preferences.Get("Usuario", "sa"); // "sa"
            string dbPassword = Preferences.Get("Senha", "abcBolinhas12345"); // "abcBolinhas12345"
            string dbComplemento = Preferences.Get("Complemento", "TrustServerCertificate=True;Encrypt=True;"); // "TrustServerCertificate=True;Encrypt=True;"
                                                                                                                // Configura��es de conex�o

            string connectionString = $"Server={dbServer};Database={dbDatabase};User Id={dbUser};Password={dbPassword};{dbComplemento}";

            // obt�m o tipo de banco de dados selecionado nas prefer�ncias

            var dbType = Preferences.Get("DatabaseType", EAppDatabaseType.SqlServer.ToString()) switch

            {
                "SqlServer" => EAppDatabaseType.SqlServer,
                "MySql" => EAppDatabaseType.MySql,
                _ => EAppDatabaseType.SqlServer

            };
            return (connectionString, dbType);
        }
    }
}