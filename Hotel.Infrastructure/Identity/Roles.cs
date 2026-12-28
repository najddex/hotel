namespace Hotel.Infrastructure.Identity;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Receptionniste = "Receptionniste";
    public const string PersonnelService = "PersonnelService";
    public const string Maintenance = "Maintenance";
    public const string Client = "Client";

    public static readonly string[] Tous = [Admin, Receptionniste, PersonnelService, Maintenance, Client];
}
