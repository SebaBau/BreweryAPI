namespace InterviewProject.Application.Breweries.Exceptions
{
    public class EmptySortByDistanceLatitudeException() : ApplicationException("'sortByDistanceLatitude' cannot be zero when sorting by distance");
}
