using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LionPetManagement_TrongLHQE180185.Repositories.Entities;

public partial class LionProfile
{
    public int LionProfileId { get; set; }

    [Required]
    public int LionTypeId { get; set; }

    [Required]
    [MinLength(4)]
    [RegularExpression(@"^([A-Z][a-z]+)(\s[A-Z][a-z]+)*$", ErrorMessage = "Each word must start with a capital letter, no special characters.")]
    public string LionName { get; set; } = null!;

    [Required]
    [Range(31, double.MaxValue, ErrorMessage = "Weight must be greater than 30.")]
    public double Weight { get; set; }

    [Required]
    public string Characteristics { get; set; } = null!;

    [Required]
    public string Warning { get; set; } = null!;

    [Required]
    public DateTime ModifiedDate { get; set; }

    public virtual LionType? LionType { get; set; }
}
