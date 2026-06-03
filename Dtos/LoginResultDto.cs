namespace RPT1.Dtos
{
    public class LoginResultDto
    {
        public bool Success { get; set; }
        public string? AccessToken { get; set; }
        public Guid? RefreshToken { get; set; }
        public string? Error { get; set; }
    }
}
