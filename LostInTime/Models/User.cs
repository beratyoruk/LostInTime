namespace LostInTime.Models;

/// <summary>
/// Giriş yapan oyuncu. LoginForm bu nesneyi oluşturur ve diğer formlara aktarır.
/// Şifre özeti (hash) bilerek burada tutulmaz; yalnızca veritabanında kalır.
/// </summary>
public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
