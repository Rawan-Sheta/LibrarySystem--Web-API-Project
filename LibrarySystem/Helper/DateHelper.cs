namespace LibrarySystem.Helper
{
    public static class DateHelper
    {
        public static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

        public static int CalculateAge(DateOnly dateOfBirth)
        {
            var today = Today;
            var age = today.Year - dateOfBirth.Year;

            if (dateOfBirth > today.AddYears(-age))
                age--;

            return age;
        }
    }
}
