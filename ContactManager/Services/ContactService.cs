using ContactManager.Data;
using ContactManager.Models;

namespace ContactManager.Services;

public class ContactService : IContactService
{
    private readonly IContactRepo _repo;
    private readonly List<Contact> _data;
    private int _nextId;

    public ContactService(IContactRepo repo, List<Contact> loaded)
    {
        _repo = repo;
        _data = loaded;
        // Generate next ID: max existing + 1, or 1 if empty
        _nextId = (_data.Count == 0) ? 1 : _data.Max(x => x.Id) + 1;
    }

    public IReadOnlyList<Contact> All() => _data;
    public Contact? Get(int id) => _data.FirstOrDefault(x => x.Id == id);

    public Contact Add(string name, string phone, string email)
    {
        Check(name, phone, email);

        var c = new Contact
        {
            Id = _nextId++,
            Name = name.Trim(),
            Phone = phone.Trim(),
            Email = email.Trim(),
            CreatedAt = DateTime.Now
        };

        _data.Add(c);
        return c;
    }

    public bool Edit(int id, string? name, string? phone, string? email)
    {
        var c = Get(id);
        if (c is null) return false;

        if (!string.IsNullOrWhiteSpace(name)) c.Name = name.Trim();
        if (!string.IsNullOrWhiteSpace(phone)) c.Phone = phone.Trim();
        if (!string.IsNullOrWhiteSpace(email)) c.Email = email.Trim();

        Check(c.Name, c.Phone, c.Email);
        return true;
    }

    public bool Delete(int id)
    {
        var c = Get(id);
        if (c is null) return false;
        _data.Remove(c);
        return true;
    }

    public List<Contact> Search(string term)
    {
        term = term.Trim();
        if (term.Length == 0) return new();

        return _data
            .Where(x =>
                x.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Phone.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Email.Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.Id)
            .ToList();
    }

    public List<Contact> FilterDomain(string domain)
    {
        // Remove leading @ and normalize domain for filtering
        domain = domain.Trim().TrimStart('@');
        if (domain.Length == 0) return new();

        return _data
            .Where(x => x.Email.EndsWith("@" + domain, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.Id)
            .ToList();
    }

    public Task SaveAsync(CancellationToken ct = default) => _repo.SaveAsync(_data, ct);

    // Validates contact data: required fields and format checks
    private static void Check(string name, string phone, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone is required.");

        var p = phone.Replace(" ", "").Replace("-", "");
        if (p.Any(ch => !char.IsDigit(ch) && ch != '+'))
            throw new ArgumentException("Phone must be digits (and optional +).");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || !email.Contains('.'))
            throw new ArgumentException("Email is invalid.");
    }
}