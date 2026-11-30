using System;
using System.Collections.Generic;
using System.Text;

namespace BookClub.DataAccess.Models.Json
{
    internal class ReviewDto
    {
        public required string ReviewId { get; set; }

        public required string BookId { get; set; }

        public required string MemberId { get; set; }

        public required int Rating { get; set; }

        public required string Comment { get; set; }

        public required DateTime Timestamp { get; set; }
    }
}
