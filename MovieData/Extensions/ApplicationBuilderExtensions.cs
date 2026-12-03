using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieData.Data;
using MovieCore.Models;

namespace MovieData.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static void SeedData(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MovieContext>();

            if (!context.Movies.Any())
            {
                var usa = new Country { Name = "USA" };
                var robertZemeckis = new Director { Name = "Robert Zemeckis", BirthYear = 1952 };
                var darrenAronofsky = new Director { Name = "Darren Aronofsky", BirthYear = 1969 };

                var drama = new Genre { Name = "Drama" };
                var romance = new Genre { Name = "Romance" };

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
                        Director = robertZemeckis,
                        Country = usa,
                        MovieGenres = new List<MovieGenre>
                        {
                            new MovieGenre { Genre = drama },
                            new MovieGenre { Genre = romance }
                        },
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
                        Director = darrenAronofsky,
                        Country = usa,
                        MovieGenres = new List<MovieGenre>
                        {
                            new MovieGenre { Genre = drama }
                        },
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
                return;
            }

            // Backfill Director, Country, and MovieGenres on already-seeded movies
            if (!context.Countries.Any() && !context.Directors.Any() && !context.Genres.Any())
            {
                var usa = new Country { Name = "USA" };
                var robertZemeckis = new Director { Name = "Robert Zemeckis", BirthYear = 1952 };
                var darrenAronofsky = new Director { Name = "Darren Aronofsky", BirthYear = 1969 };
                var drama = new Genre { Name = "Drama" };
                var romance = new Genre { Name = "Romance" };

                var forrest = context.Movies.Include(m => m.MovieGenres).FirstOrDefault(m => m.Title == "Forrest Gump");
                if (forrest != null)
                {
                    forrest.Country = usa;
                    forrest.Director = robertZemeckis;
                    forrest.MovieGenres.Add(new MovieGenre { Genre = drama });
                    forrest.MovieGenres.Add(new MovieGenre { Genre = romance });
                }

                var whale = context.Movies.Include(m => m.MovieGenres).FirstOrDefault(m => m.Title == "The Whale");
                if (whale != null)
                {
                    whale.Country = usa;
                    whale.Director = darrenAronofsky;
                    whale.MovieGenres.Add(new MovieGenre { Genre = drama });
                }

                context.SaveChanges();
            }
        }
    }
}