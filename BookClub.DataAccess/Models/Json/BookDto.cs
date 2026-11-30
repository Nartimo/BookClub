using System;
using System.Collections.Generic;
using System.Text;

namespace BookClub.DataAccess.Models.Json
{
    internal class BookDto
    {
        public required string BookId { get; set; }

        public required string Title { get; set; }

        public required string Author { get; set; }

        public required string Isbn { get; set; }

        public required int PublishedYear { get; set; }

        public required string CategoryId { get; set; }

        public required bool Active { get; set; }
    }
}
