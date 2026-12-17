using Microsoft.AspNetCore.Connections;
using System.Text;

namespace FixedIncomeService
{
    public class TerminalConnectionHandler : ConnectionHandler
    {
        private readonly IServiceScopeFactory _scopeFactory;
        public TerminalConnectionHandler(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }
        public override async Task OnConnectedAsync(ConnectionContext connection)
        {
            var encoding = new UTF8Encoding(false);
            using var reader = new StreamReader(connection.Transport.Input.AsStream(), encoding);
            await using var writer = new StreamWriter(connection.Transport.Output.AsStream(), encoding)
            {
                AutoFlush = true
            };
            await using var scope = _scopeFactory.CreateAsyncScope();
            var commandService = scope.ServiceProvider.GetRequiredService<CommandsService>();

            await writer.WriteLineAsync(
                "Connection Established with the FixedIncomeService. Type \"help\" to see usage");
            while (!connection.ConnectionClosed.IsCancellationRequested)
            {
                await writer.WriteAsync("fixedIncomeService> ");
                var line = await reader.ReadLineAsync(connection.ConnectionClosed);
                if(line is null) //closed terminal/connection lost
                {
                    break;
                }
                var trimmed = line.Trim();
                if(string.IsNullOrEmpty(trimmed))
                {
                    continue;
                }
                if (trimmed.Equals("exit", StringComparison.CurrentCultureIgnoreCase))
                {
                    break;
                }

                var parts = CleanUserInput(trimmed).Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var command = parts[0];
                var args = parts.Skip(1).ToArray();
                try
                {
                    var result = await commandService.ExecuteAsync(command, args, connection.ConnectionClosed);
                    await writer.WriteLineAsync(result.ToString());
                }
                catch(Exception ex)
                {
                    await writer.WriteLineAsync($"Error: {ex.Message}");
                }
            }
        }
        /// <summary>
        /// Sanityze the command when a user makes a typing error
        /// </summary>
        /// <param name="input">raw command text</param>
        /// <returns>Sanityzed input</returns>
        private string CleanUserInput(string input)
        {
            StringBuilder builder = new StringBuilder();
            char backspace = '\b';
            char backspaceDeleteLinux = '\x7f';
            foreach (char c in input)
            {
                if ((c == backspace || c == backspaceDeleteLinux)
                    && builder.Length != 0)
                {
                    builder.Length--;
                }
                else if (!char.IsControl(c))
                {
                    builder.Append(c);
                }
            }
            return builder.ToString().Trim();
        }
    }
}