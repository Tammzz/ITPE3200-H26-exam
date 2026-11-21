using Microsoft.AspNetCore.Identity;
using RoomBooking.Service;

namespace RoomBooking.DAL;

/* SAMPLE DATA: the five demo student accounts from the account review (docs/reviews/authentication-review.md#student-profiles).
They are created through AccountService, so Identity hashes the password and the normal password and profile checks apply.
Existing accounts are left alone: seeding never duplicates an account or resets a password a student has changed. */
public static class DemoAccounts
{
    // Shared demo password, documented in the README for testers and examiners. It meets the registration password rules.
    public const string Password = "tst123.stalder!";

    private static readonly (string Email, string Name, string Programme, int? GraduationYear)[] Profiles =
    [
        ("student-01@alderwick.edu", "Miya Cruz", "Bachelor in IT (BIT)", 2027),
        ("student-02@alderwick.edu", "Alex Chen", "MSc in Nursing", 2028),
        ("student-03@alderwick.edu", "Idris Bayan", "BSc in Astrobiology", 2029),
        ("student-04@alderwick.edu", "Jonas Larsen", "Bachelor in IT", 2027),
        ("student-05@alderwick.edu", "Sara Adams", "MSc in Nursing", 2028),
    ];

    // Runs on every startup, after rooms and bookings, so a database that already has rooms still gets the accounts.
    public static async Task Seed(IServiceProvider services, ILogger logger)
    {
        foreach (var profile in Profiles)
        {
            // A fresh scope (and DbContext) per account, so a failed account cannot leave tracked changes for the next one.
            using var scope = services.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            if (await users.FindByEmailAsync(profile.Email) != null) continue;

            var accounts = scope.ServiceProvider.GetRequiredService<IAccountService>();
            var result = await accounts.CreateAccount(profile.Email, Password,
                new StudentProfileInput(profile.Name, profile.Programme, profile.GraduationYear));

            if (result.Status == ResultsFromRegistration.Registered)
                logger.LogInformation("[DemoAccounts] Created demo account {Email}", profile.Email);
            else
                logger.LogError("[DemoAccounts] Demo account {Email} was not created: {Status} {Fields}", profile.Email, result.Status,
                    string.Join(", ", result.FieldErrors?.Keys ?? []));
        }
    }
}
