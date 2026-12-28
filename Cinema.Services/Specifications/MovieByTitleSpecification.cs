using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class MovieByTitleSpecification : BaseSpecification<Movie>
    {
        public MovieByTitleSpecification(string title)
            : base(m => m.Title == title)
        {
        }
    }
}
