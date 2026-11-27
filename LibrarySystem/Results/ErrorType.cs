namespace LibrarySystem.Results
{
    public enum ErrorType
    {
        None,
        Validation,   // 400
        NotFound,     // 404
        Conflict      // 409
    }
}
