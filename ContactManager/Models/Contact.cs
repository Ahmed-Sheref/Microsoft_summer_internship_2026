namespace ContactManager.Models;

// Contact entity model with core properties
public class Contact
{
    public int Id { get; set; }                 
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}