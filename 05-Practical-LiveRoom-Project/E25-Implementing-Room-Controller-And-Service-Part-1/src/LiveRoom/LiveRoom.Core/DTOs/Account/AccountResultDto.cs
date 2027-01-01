namespace LiveRoom.Core.DTOs.Account
{
    public class AccountResultDto
    {
        public bool Succeeded { get; set; }
        public IReadOnlyList<string> Errors { get; set; }

        private AccountResultDto(bool succeeded, IReadOnlyList<string> errors)
        {
            Succeeded = succeeded;
            Errors = errors;
        }

        public static AccountResultDto Success()
        {
            return new AccountResultDto(true, Array.Empty<string>());
        }

        public static AccountResultDto Failure(IEnumerable<string> errors)
        {
            var errorList = errors
                .Where(error => !string.IsNullOrWhiteSpace(error))
                .ToArray();

            return new AccountResultDto(false, errorList);
        }
    }
}
