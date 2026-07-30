namespace LibraryManagement.Domain.Entities;

public class Member
{
    public Guid Id { get; private set; }

    public string MemberNumber { get; private set; } = string.Empty;

    public string FullName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string Phone { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Member()
    {
    }

    public Member(
        string memberNumber,
        string fullName,
        string email,
        string phone)
    {
        if (string.IsNullOrWhiteSpace(memberNumber))
        {
            throw new ArgumentException(
                "Member number is required.",
                nameof(memberNumber));
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException(
                "Member name is required.",
                nameof(fullName));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException(
                "Member email is required.",
                nameof(email));
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ArgumentException(
                "Member phone is required.",
                nameof(phone));
        }

        Id = Guid.NewGuid();
        MemberNumber = memberNumber.Trim().ToUpperInvariant();
        FullName = fullName.Trim();
        Email = email.Trim().ToLowerInvariant();
        Phone = phone.Trim();
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        string fullName,
        string email,
        string phone)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException(
                "Member name is required.",
                nameof(fullName));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException(
                "Member email is required.",
                nameof(email));
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ArgumentException(
                "Member phone is required.",
                nameof(phone));
        }

        FullName = fullName.Trim();
        Email = email.Trim().ToLowerInvariant();
        Phone = phone.Trim();
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}