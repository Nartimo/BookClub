using System;
using System.Collections.Generic;
using System.Text;

namespace BookClub.DataAccess.Models.Json
{
    internal class ClubDto
    {
        public required string ClubId { get; set; }

        public required string Name { get; set; }

        public required string Description { get; set; }

        public required string CategoryId { get; set; }

        public required string LeaderId { get; set; }

        public required List<string> MemberIds { get; set; }

        public required bool Active { get; set; }
    }
}
