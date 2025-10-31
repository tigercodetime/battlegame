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
    public class CreateAsset
    {
        private readonly BattleGameContext _context;
        public CreateAsset(BattleGameContext context) { _context = context; }

        [FunctionName("createasset")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "createasset")] HttpRequest req)
        {
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var asset = JsonConvert.DeserializeObject<Asset>(body);
            if (asset == null) return new BadRequestObjectResult(new { message = "Invalid payload" });
            _context.Assets.Add(asset);
            await _context.SaveChangesAsync();
            return new OkObjectResult(new { message = "Asset created", assetId = asset.AssetId });
        }
    }
}