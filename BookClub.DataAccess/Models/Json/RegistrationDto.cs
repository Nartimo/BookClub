using BookClub.BusinessEntity.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookClub.DataAccess.Models.Json
{
    internal class RegistrationDto
    {
        public required string RegistrationId { get; set; }

        public required string EventId { get; set; }

        public required string MemberId { get; set; }

        public required DateTime RegisteredAt { get; set; }

        public required RegistrationStatus Status { get; set; }
    }
}
