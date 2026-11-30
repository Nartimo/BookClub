using System;
using System.Collections.Generic;
using System.Text;

namespace BookClub.DataAccess.Models.Json
{
    internal class CategoryDto
    {
        public required string CategoryId { get; set; }

        public required string Name { get; set; }

        public required bool Active { get; set; }
    }
}