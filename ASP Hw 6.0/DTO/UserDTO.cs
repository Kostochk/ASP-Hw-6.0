namespace ASPHw6._0.DTO
{
    public record UserCreateDTO ( DateTime DateOfBirth, string PhoneNumber, string Email, string Name, string LastName );

    public record UserReadDTO (int Id, DateTime DateOfBirth, string PhoneNumber, string Email, string Name, string LastName);
}
