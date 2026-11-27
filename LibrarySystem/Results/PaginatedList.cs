namespace LibrarySystem.Results
{
    public class PaginatedList<T>
    {
        // Attributes
        private const int MaxPageSize = 20;
        private const int DefaultPageSize = 10;
        private int _pageSize = DefaultPageSize;
        private int _pageNumber = 1;

        // Properties
        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = (value < 1) ? 1 : value;
        }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value < 1) ? DefaultPageSize : (value > MaxPageSize) ? MaxPageSize : value;
        }

        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }

        public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>();

        // Convert PaginatedList<Entity> => PaginatedList<Dto>
        public PaginatedList<TResult> Map<TResult>(Func<IEnumerable<T>, IEnumerable<TResult>> mapFunction)
            => new PaginatedList<TResult>
            {
                PageNumber = PageNumber,
                PageSize = PageSize,
                TotalRecords = TotalRecords,
                TotalPages = TotalPages,
                Data = mapFunction(Data)
            };
    }
}
