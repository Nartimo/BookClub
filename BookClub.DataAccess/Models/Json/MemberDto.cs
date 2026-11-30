using BookClub.BusinessEntity.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookClub.DataAccess.Models.Json
{
    internal class MemberDto
    {
        public required string MemberId { get; set; }

        public required string Name { get; set; }

        public required string Email { get; set; }

        public required Role Role { get; set; }
    }
}
