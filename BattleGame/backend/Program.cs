using Microsoft.Azure.Functions.Worker.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using BattleGame.Data;

var host = new HostBuilder()
    .ConfigureAppConfiguration(c => {
        c.AddJsonFile("local.settings.json", optional: true, reloadOnChange: true);
    })
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(s => {
        var conf = s.BuildServiceProvider().GetRequiredService<IConfiguration>();
        string conn = conf.GetConnectionString("BattleGameDb") ?? Environment.GetEnvironmentVariable("ConnectionStrings:BattleGameDb");
        s.AddDbContext<BattleGameContext>(options => options.UseSqlServer(conn));
    })
    .Build();

host.Run();