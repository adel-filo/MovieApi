using MovieApi.Data;
using MovieApi.Models;

namespace MovieApi.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static void SeedData(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MovieContext>();

            if (context.Movies.Any())
            {
                return;
            }

            var tomHanks = new Actor { Name = "Tom Hanks", BirthYear = 1956 };
            var robinWright = new Actor { Name = "Robin Wright", BirthYear = 1966 };
            var brendanFraser = new Actor { Name = "Brendan Fraser", BirthYear = 1968 };
            var sadieSink = new Actor { Name = "Sadie Sink", BirthYear = 2002 };

            var movies = new List<Movie>
            {
                new Movie
                {
                    Title = "Forrest Gump",
                    Year = 1994,
                    Genre = "Drama",
                    Duration = 142,
                    Details = new MovieDetails
                    {
                        Synopsis = "The history of the United States from the 1950s to the '70s unfolds from the perspective of an Alabama man.",
                        Language = "English",
                        Budget = 55000000
                    },
                    Reviews = new List<Review>
                    {
                        new Review { ReviewerName = "Anna", Comment = "An unforgettable classic.", Rating = 5 },
                        new Review { ReviewerName = "Erik", Comment = "Great storytelling and soundtrack.", Rating = 5 }
                    },
                    MovieActors = new List<MovieActor>
                        {
                            new MovieActor { Actor = tomHanks, Role = "Forrest Gump" },
                            new MovieActor { Actor = robinWright, Role = "Jenny Curran" }
                        }
                },
                new Movie
                {
                    Title = "The Whale",
                    Year = 2022,
                    Genre = "Drama",
                    Duration = 117,
                    Details = new MovieDetails
                    {
                        Synopsis = "A reclusive, morbidly obese English teacher attempts to reconnect with his estranged teenage daughter.",
                        Language = "English",
                        Budget = 3000000
                    },
                    Reviews = new List<Review>
                    {
                        new Review { ReviewerName = "Sara", Comment = "Powerful performances throughout.", Rating = 4 }
                    },
                    MovieActors = new List<MovieActor>
                        {
                            new MovieActor { Actor = brendanFraser, Role = "Charlie" },
                            new MovieActor { Actor = sadieSink, Role = "Ellie" }
                        }
                }
            };

            context.Movies.AddRange(movies);
            context.SaveChanges();
        }
    }
}