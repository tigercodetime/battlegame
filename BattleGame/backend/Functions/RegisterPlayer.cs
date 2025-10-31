using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using BattleGame.Data;
using BattleGame.Models;

namespace BattleGame.Functions
{
    public class RegisterPlayer
    {
        private readonly BattleGameContext _context;
        public RegisterPlayer(BattleGameContext context) { _context = context; }

        [FunctionName("registerplayer")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "registerplayer")] HttpRequest req)
        {
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var player = JsonConvert.DeserializeObject<Player>(body);
            if (player == null) return new BadRequestObjectResult(new { message = "Invalid payload" });
            _context.Players.Add(player);
            await _context.SaveChangesAsync();
            return new OkObjectResult(new { message = "Player registered", playerId = player.PlayerId });
        }
    }
}