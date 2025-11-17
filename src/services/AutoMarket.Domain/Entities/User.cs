using AutoMarket.Domain.Common;
using AutoMarket.Domain.Enumerations;
using AutoMarket.Domain.ValueObjects;

namespace AutoMarket.Domain.Entities;

public class User : Entity<UserId>
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public Email Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string? PhoneNumber { get; private set; }
    public Address? ShippingAddress { get; private set; }
    public Address? BillingAddress { get; private set; }
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LastLoginAt { get; private set; }

    private User(UserId id, string firstName, string lastName, Email email, string passwordHash, UserRole role)
        : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        IsActive = true;
    }

    private User() : base()
    {
        FirstName = default!;
        LastName = default!;
        Email = default!;
        PasswordHash = default!;
    }

    public static User Create(string firstName, string lastName, Email email, string passwordHash, UserRole role = UserRole.Customer)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty", nameof(lastName));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be empty", nameof(passwordHash));

        return new User(
            UserId.New(),
            firstName.Trim(),
            lastName.Trim(),
            email,
            passwordHash,
            role
        );
    }

    public string GetFullName() => $"{FirstName} {LastName}";

    public void UpdateName(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty", nameof(lastName));

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        UpdateTimestamp();
    }

    public void UpdateEmail(Email email)
    {
        Email = email;
        UpdateTimestamp();
    }

    public void UpdatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be empty", nameof(passwordHash));

        PasswordHash = passwordHash;
        UpdateTimestamp();
    }

    public void UpdatePhoneNumber(string? phoneNumber)
    {
        PhoneNumber = phoneNumber?.Trim();
        UpdateTimestamp();
    }

    public void UpdateShippingAddress(Address? address)
    {
        ShippingAddress = address;
        UpdateTimestamp();
    }

    public void UpdateBillingAddress(Address? address)
    {
        BillingAddress = address;
        UpdateTimestamp();
    }

    public void PromoteToAdmin()
    {
        Role = UserRole.Admin;
        UpdateTimestamp();
    }

    public void DemoteToCustomer()
    {
        Role = UserRole.Customer;
        UpdateTimestamp();
    }

    public void Activate()
    {
        IsActive = true;
        UpdateTimestamp();
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public bool IsAdmin() => Role == UserRole.Admin;
}
