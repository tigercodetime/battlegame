using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BattleGame.Models
{
    public class PlayerAsset
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid PlayerId { get; set; }
        [Required]
        public Guid AssetId { get; set; }

        [ForeignKey(nameof(PlayerId))]
        public Player? Player { get; set; }
        [ForeignKey(nameof(AssetId))]
        public Asset? Asset { get; set; }
    }
}