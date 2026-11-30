using System;
using System.Collections.Generic;
using System.Text;

namespace BookClub.DataAccess.Models.Json
{
    internal class EventDto
    {
        public required string EventId { get; set; }

        public required string ClubId { get; set; }

        public required string BookId { get; set; }

        public required string Title { get; set; }

        public required DateTime DateTime { get; set; }

        public required string Location { get; set; }

        public required int MaxCapacity { get; set; }

        public required DateTime Deadline { get; set; }

        public required bool Active { get; set; }
    }
}
