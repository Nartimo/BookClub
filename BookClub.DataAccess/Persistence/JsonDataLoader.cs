using BookClub.BusinessEntity.Entities;
using BookClub.BusinessEntity.Enums;
using BookClub.DataAccess.Interfaces;
using BookClub.DataAccess.Models.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BookClub.DataAccess.Persistence
{
    public class JsonDataLoader
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = false,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            Converters =
            {
                new JsonStringEnumConverter(
                    JsonNamingPolicy.CamelCase,
                    allowIntegerValues: false)
            }
        };

        public DataContext Load(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            BookClubDataDto data = Deserialize(filePath);

            this.ValidateStructure(data);

            DataContext dataContext = new ();

            this.LoadMembers(dataContext, data.Members);
            this.LoadCategories(dataContext, data.Categories);
            this.LoadBooks(dataContext, data.Books);
            this.LoadClubs(dataContext, data.Clubs);
            this.LoadEvents(dataContext, data.Events);
            this.LoadRegistrations(dataContext, data.Registrations);
            this.LoadReviews(dataContext, data.Reviews);

            this.ValidateDataIntegrity(dataContext);

            return dataContext;
        }

        private BookClubDataDto Deserialize(string filePath)
        {
            string jsonContent = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<BookClubDataDto>(jsonContent, _jsonOptions)
                ?? throw new JsonException("Failed to deserialize JSON data.");
        }

        private static T ResolveReference<T>(IRepository<T> repository, string id, string source) where T : BaseEntity
        {
            return repository.GetById(id) ?? throw new InvalidOperationException(
            $"{source} references a non-existent " +
            $"{typeof(T).Name} with ID '{id}'.");
        }

        private static void ValidateCollection<T>(IEnumerable<T>? collection, string source) where T : class
        {
            if (collection is null)
            {
                throw new JsonException(
                    $"Collection '{source}' cannot be null.");
            }

            if (collection.Any(item => item is null))
            {
                throw new JsonException(
                    $"Collection '{source}' cannot contain null elements.");
            }
        }

        private void LoadMembers(DataContext dataContext, IEnumerable<MemberDto> memberDtos)
        {
            foreach (var memberDto in memberDtos)
            {
                Member member = new(
                    memberDto.MemberId,
                    memberDto.Name,
                    memberDto.Email,
                    memberDto.Role);
                dataContext.Members.Add(member);
            }
        }

        private void LoadCategories(DataContext dataContext, IEnumerable<CategoryDto> categoryDtos)
        {
            foreach (var categoryDto in categoryDtos)
            {
                Category category = new(
                    categoryDto.CategoryId,
                    categoryDto.Name,
                    categoryDto.Active);
                dataContext.Categories.Add(category);
            }
        }

        private void LoadBooks(DataContext dataContext, IEnumerable<BookDto> bookDtos)
        {
            foreach (var bookDto in bookDtos)
            {
                string source = $"Book '{bookDto.BookId}'";

                Category category = ResolveReference(dataContext.Categories, bookDto.CategoryId, source);
                Book book = new Book(
                    bookDto.BookId,
                    bookDto.Title,
                    bookDto.Author,
                    bookDto.Isbn,
                    bookDto.PublishedYear,
                    category,
                    bookDto.Active);

                dataContext.Books.Add(book);
            }
        }

        private void LoadClubs(DataContext dataContext, IEnumerable<ClubDto> clubDtos)
        {
            foreach (var clubDto in clubDtos)
            {
                string source = $"Club '{clubDto.ClubId}'";

                Member leader = ResolveReference(dataContext.Members, clubDto.LeaderId, source);

                Category category = ResolveReference(dataContext.Categories, clubDto.CategoryId, source);

                List<Member> initialMembers = clubDto.MemberIds.Select(id => ResolveReference(dataContext.Members, id, source)).ToList();

                Club club = new(
                    clubDto.ClubId,
                    clubDto.Name,
                    clubDto.Description,
                    category,
                    leader,
                    clubDto.Active,
                    initialMembers);

                dataContext.Clubs.Add(club);
            }
        }

        private void LoadEvents(DataContext dataContext, IEnumerable<EventDto> eventDtos)
        {
            foreach (var eventDto in eventDtos)
            {
                string source = $"Event '{eventDto.EventId}'";

                Club club = ResolveReference(dataContext.Clubs, eventDto.ClubId, source);

                Book book = ResolveReference(dataContext.Books, eventDto.BookId, source);

                Event newEvent = new(
                    eventDto.EventId,
                    club,
                    book,
                    eventDto.Title,
                    eventDto.DateTime,
                    eventDto.Location,
                    eventDto.MaxCapacity,
                    eventDto.Deadline,
                    eventDto.Active);

                dataContext.Events.Add(newEvent);
            }
        }

        private void LoadRegistrations(DataContext dataContext, IEnumerable<RegistrationDto> registrationDtos)
        {
            foreach (var registrationDto in registrationDtos)
            {
                string source = $"Registration '{registrationDto.RegistrationId}'";

                Event eventEntity = ResolveReference(dataContext.Events, registrationDto.EventId, source);

                Member member = ResolveReference(dataContext.Members, registrationDto.MemberId, source);

                Registration registration = new(
                    registrationDto.RegistrationId,
                    eventEntity,
                    member,
                    registrationDto.RegisteredAt,
                    registrationDto.Status);
                dataContext.Registrations.Add(registration);
            }
        }

        private void LoadReviews(DataContext dataContext, IEnumerable<ReviewDto> reviewDtos)
        {
            foreach (var reviewDto in reviewDtos)
            {
                string source = $"Review '{reviewDto.ReviewId}'";

                Book book = ResolveReference(dataContext.Books, reviewDto.BookId, source);

                Member member = ResolveReference(dataContext.Members, reviewDto.MemberId, source);

                Review review = new(
                    reviewDto.ReviewId,
                    book,
                    member,
                    reviewDto.Rating,
                    reviewDto.Comment,
                    reviewDto.Timestamp);

                dataContext.Reviews.Add(review);
            }
        }

        private void ValidateStructure(BookClubDataDto data)
        {
            ValidateCollection(data.Members, "members");
            ValidateCollection(data.Categories, "categories");
            ValidateCollection(data.Books, "books");
            ValidateCollection(data.Clubs, "clubs");
            ValidateCollection(data.Events, "events");
            ValidateCollection(data.Registrations, "registrations");
            ValidateCollection(data.Reviews, "reviews");

            foreach (var clubDto in data.Clubs)
            {
                ValidateCollection(
                    clubDto.MemberIds,
                    $"Club '{clubDto.ClubId}'.memberIds");
            }
        }

        private void ValidateRegistrationUniqueness(IEnumerable<Registration> registrations)
        {
            HashSet<(string EventId, string MemberId)> uniqueRegistrations = new();

            foreach (var registration in registrations)
            {
                if (!uniqueRegistrations.Add(
                    (registration.Event.Id, registration.Member.Id)))
                {
                    throw new InvalidOperationException(
                        $"Member '{registration.Member.Id}' has multiple " +
                        $"registrations for event '{registration.Event.Id}'.");
                }
            }
        }

        private void ValidateReviewUniqueness(IEnumerable<Review> reviews)
        {
            HashSet<(string BookId, string MemberId)> uniqueReviews = new();

            foreach (var review in reviews)
            {
                if (!uniqueReviews.Add(
                    (review.Book.Id, review.Member.Id)))
                {
                    throw new InvalidOperationException(
                        $"Member '{review.Member.Id}' has multiple " +
                        $"reviews for book '{review.Book.Id}'.");
                }
            }
        }

        private void ValidateRegistrationMembership(IEnumerable<Registration> registrations)
        {
            foreach (var registration in registrations)
            {
                if (!registration.Event.Club.IsMember(registration.Member))
                {
                    throw new InvalidOperationException(
                        $"Member '{registration.Member.Id}' is not a member " +
                        $"of club '{registration.Event.Club.Id}' associated " +
                        $"with event '{registration.Event.Id}'.");
                }
            }
        }

        private void ValidateEventRegistrations(IEnumerable<Registration> registrations)
        {
            var eventRegistrations = registrations
                .GroupBy(r => r.Event);

            foreach (var group in eventRegistrations)
            {
                Event eventEntity = group.Key;

                int confirmedCount = group.Count(
                    r => r.Status == RegistrationStatus.Confirmed);

                int waitlistedCount = group.Count(
                    r => r.Status == RegistrationStatus.Waitlisted);

                if (confirmedCount > eventEntity.MaxParticipants)
                {
                    throw new InvalidOperationException(
                        $"Event '{eventEntity.Id}' exceeds its maximum capacity. " +
                        $"Confirmed registrations: {confirmedCount}, " +
                        $"maximum capacity: {eventEntity.MaxParticipants}.");
                }

                if (eventEntity.Active &&
                    confirmedCount < eventEntity.MaxParticipants &&
                    waitlistedCount > 0)
                {
                    throw new InvalidOperationException(
                        $"Event '{eventEntity.Id}' has waitlisted registrations " +
                        $"despite having available capacity.");
                }
            }
        }

        private void ValidateDataIntegrity(DataContext dataContext)
        {
            var registrations = dataContext.Registrations.GetAll();
            var reviews = dataContext.Reviews.GetAll();

            ValidateRegistrationUniqueness(registrations);
            ValidateRegistrationMembership(registrations);
            ValidateEventRegistrations(registrations);
            ValidateReviewUniqueness(reviews);
        }
    }
}
