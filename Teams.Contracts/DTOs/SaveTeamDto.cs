using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Teams.Contracts.Validation;

namespace Teams.Contracts.DTOs
{
    public class SaveTeamDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int StadiumCapacity { get; set; }

        [EstablishedDate]
        public DateOnly EstablishedDate { get; set; }

        [CrestImage]
        public byte[]? CrestImage { get; set; }
    }
}
