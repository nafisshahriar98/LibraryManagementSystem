namespace LibraryManagement.Domain.Entities;

public class Branch
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    public string Phone { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Branch()
    {
    }

    public Branch(
        string name,
        string code,
        string address,
        string phone)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Branch name is required.",
                nameof(name));
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException(
                "Branch code is required.",
                nameof(code));
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ArgumentException(
                "Branch address is required.",
                nameof(address));
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ArgumentException(
                "Branch phone is required.",
                nameof(phone));
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
        Address = address.Trim();
        Phone = phone.Trim();
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        string name,
        string address,
        string phone)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Branch name is required.",
                nameof(name));
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ArgumentException(
                "Branch address is required.",
                nameof(address));
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ArgumentException(
                "Branch phone is required.",
                nameof(phone));
        }

        Name = name.Trim();
        Address = address.Trim();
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