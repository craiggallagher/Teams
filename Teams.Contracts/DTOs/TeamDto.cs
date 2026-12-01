using System;
using System.Collections.Generic;
using System.Text;

namespace Teams.Contracts.DTOs
{
    internal class TeamDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int StadiumCapacity { get; set; }
        public DateOnly EstablishedDate { get; set; }
        public byte[]? CreestImage { get; set; }
    }
}
