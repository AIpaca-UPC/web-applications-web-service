using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace AIpaca.Rumbo.Platform.Profiles.Domain.Model.Aggregates;

public partial class Profile : AggregateRoot
{
    public Profile()
    {
        Name = new PersonName();
    }
    
    public Profile(AccountId accountId, string firstName, string lastName, 
        string phoneNumber, EProfileType profileType)
    {
        AccountId = accountId;
        Name = new PersonName(firstName, lastName);
        PhoneNumber = new PhoneNumber(phoneNumber);
        ProfileType = profileType;
    }
    
    public Profile(CreateProfileCommand command)
    {
        AccountId = command.AccountId;
        Name = new PersonName(command.FirstName, command.LastName);
        PhoneNumber = new PhoneNumber(command.PhoneNumber);
        ProfileType = command.ProfileType;
    }

    public ProfileId Id { get; private set; }
    
    public AccountId AccountId { get; private set; }
    public PersonName Name { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }
    public EProfileType ProfileType { get; private set; }
    
    public string FullName => Name.FullName;

    /// <summary>
    /// Longest first or last name the profile stores.
    /// </summary>
    public const int NameMaxLength = 40;

    /// <summary>
    /// Whether a name and a phone number are acceptable for a profile.
    /// </summary>
    /// <remarks>
    /// The phone is a Peruvian mobile number: nine digits, no country code, which is what the
    /// column holds. The rule is checked here and not in the PhoneNumber value object on
    /// purpose: Entity Framework builds that value object when it reads a row, and a profile
    /// stored before this rule existed must still be readable.
    /// </remarks>
    public static bool HasValidContact(string? firstName, string? lastName, string? phoneNumber) =>
        !string.IsNullOrWhiteSpace(firstName) && firstName.Trim().Length <= NameMaxLength
        && !string.IsNullOrWhiteSpace(lastName) && lastName.Trim().Length <= NameMaxLength
        && phoneNumber is not null && phoneNumber.Trim().Length == 9 && phoneNumber.Trim().All(char.IsAsciiDigit);

    /// <summary>
    /// Corrects how the person is named and reached.
    /// </summary>
    /// <exception cref="ArgumentException">The name or the phone number is not acceptable.</exception>
    public void UpdateContact(string firstName, string lastName, string phoneNumber)
    {
        if (!HasValidContact(firstName, lastName, phoneNumber))
            throw new ArgumentException("A profile needs a first and a last name and a nine-digit phone number.");

        Name = new PersonName(firstName.Trim(), lastName.Trim());
        PhoneNumber = new PhoneNumber(phoneNumber.Trim());
    }
}
