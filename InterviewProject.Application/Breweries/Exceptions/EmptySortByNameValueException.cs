namespace InterviewProject.Application.Breweries.Exceptions
{
    public class EmptySortByNameValueException() : ApplicationException("'sortByNameValue' cannot be empty when sorting by name");
}
