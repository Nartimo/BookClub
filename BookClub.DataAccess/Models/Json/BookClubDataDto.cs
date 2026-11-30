using System;
using System.Collections.Generic;
using System.Text;

namespace BookClub.DataAccess.Models.Json
{
    internal class BookClubDataDto
    {
        public required List<CategoryDto> Categories { get; set; }

        public required List<MemberDto> Members { get; set; }

        public required List<BookDto> Books { get; set; }

        public required List<ClubDto> Clubs { get; set; }

        public required List<EventDto> Events { get; set; }

        public required List<RegistrationDto> Registrations { get; set; }

        public required List<ReviewDto> Reviews { get; set; }
    }
}
