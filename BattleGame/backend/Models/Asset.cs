using System;
using System.ComponentModel.DataAnnotations;

namespace BattleGame.Models
{
    public class Asset
    {
        [Key]
        public Guid AssetId { get; set; } = Guid.NewGuid();
        public string? AssetName { get; set; }
        public int LevelRequire { get; set; }
    }
}