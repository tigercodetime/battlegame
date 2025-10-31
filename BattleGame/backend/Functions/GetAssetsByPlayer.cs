using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using BattleGame.Data;

namespace BattleGame.Functions
{
    public class GetAssetsByPlayer
    {
        private readonly BattleGameContext _context;
        public GetAssetsByPlayer(BattleGameContext context) { _context = context; }

        [FunctionName("getassetsbyplayer")]
        public IActionResult Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "getassetsbyplayer/{playerId}")] HttpRequest req,
            string playerId)
        {
            if (!System.Guid.TryParse(playerId, out var pid))
                return new BadRequestObjectResult(new { message = "playerId must be GUID" });

            var result = (from p in _context.Players
                         join pa in _context.PlayerAssets on p.PlayerId equals pa.PlayerId
                         join a in _context.Assets on pa.AssetId equals a.AssetId
                         where p.PlayerId == pid
                         select new
                         {
                             PlayerName = p.PlayerName,
                             Level = p.Level,
                             Age = p.Age,
                             AssetName = a.AssetName
                         }).ToList();

            return new OkObjectResult(result);
        }
    }
}