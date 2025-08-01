namespace InterviewProject.Application.Breweries.Exceptions
{
    public class EmptySearchValueException() : ApplicationException("'searchValue' cannot be zero when sorting by distance");
}
