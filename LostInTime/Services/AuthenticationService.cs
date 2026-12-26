using System.Text.RegularExpressions;
using LostInTime.Database;
using LostInTime.Helpers;
using LostInTime.Models;
using Microsoft.Data.Sqlite;

namespace LostInTime.Services;

/// <summary>Kayıt olma ve giriş yapma işlemleri.</summary>
public class AuthenticationService
{
    public const int MinPasswordLength = 8;
    private const int SqliteConstraintError = 19;

    /// <summary>
    /// Yeni oyuncu kaydeder. Başarılıysa null, değilse ekranda gösterilecek hata mesajını döndürür.
    /// </summary>
    public string? Register(string username, string email, string password, string passwordRepeat)
    {
        username = username.Trim();
        email = email.Trim();

        string? error = ValidateRegistration(username, email, password, passwordRepeat);
        if (error is not null)
            return error;

        try
        {
            using SqliteConnection connection = DatabaseManager.OpenConnection();
            // Kullanıcı ve ilerleme satırları birlikte eklenmeli: biri hata verirse ikisi de geri alınır.
            using SqliteTransaction transaction = connection.BeginTransaction();

            DatabaseManager.Execute(connection, transaction,
                "INSERT INTO Users (Username, Email, PasswordHash, CreatedAt) VALUES (@name, @email, @hash, @date)",
                ("@name", username), ("@email", email),
                ("@hash", PasswordHelper.HashPassword(password)),
                ("@date", DatabaseManager.ToDbDate(DateTime.Now)));

            long userId = (long)DatabaseManager.Scalar(connection, transaction, "SELECT last_insert_rowid()")!;

            // Her bölüm için bir ilerleme satırı: yalnızca 1. bölüm açık başlar.
            DatabaseManager.Execute(connection, transaction, @"
                INSERT INTO UserProgress (UserId, LevelId, IsUnlocked, IsCompleted, BestScore)
                SELECT @user, LevelId, CASE WHEN LevelId = 1 THEN 1 ELSE 0 END, 0, 0 FROM Levels",
                ("@user", userId));

            transaction.Commit();
            return null;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == SqliteConstraintError)
        {
            return "Bu kullanıcı adı zaten alınmış.";
        }
    }

    private static string? ValidateRegistration(string username, string email, string password, string passwordRepeat)
    {
        if (username == "" || email == "" || password == "" || passwordRepeat == "")
            return "Lütfen bütün alanları doldur.";
        if (!Regex.IsMatch(username, @"^[\p{L}\d_]{3,20}$"))
            return "Kullanıcı adı 3-20 karakter olmalı; harf, rakam ve _ içerebilir.";
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$"))
            return "Geçerli bir e-posta adresi gir (ör. ad@site.com).";
        if (password.Length < MinPasswordLength)
            return $"Şifre en az {MinPasswordLength} karakter olmalı.";
        if (password != passwordRepeat)
            return "Şifreler birbiriyle eşleşmiyor.";

        bool nameTaken = DatabaseManager.Query("SELECT UserId FROM Users WHERE IsSameName(Username, @name)",
            reader => reader.GetInt32(0), ("@name", username)).Count > 0;
        return nameTaken ? "Bu kullanıcı adı zaten alınmış." : null;
    }

    /// <summary>Bilgiler doğruysa User nesnesini, yanlışsa null döndürür.</summary>
    public User? Login(string username, string password)
    {
        // Eskiden "Ömer" ve "ömer" ayrı ayrı kaydolabiliyordu. Öyle iki hesap varsa ikisine de girilebilsin
        // diye bütün eşleşenlere bakılır; tam olarak yazılan ad önce gelir.
        var rows = DatabaseManager.Query(@"
            SELECT UserId, Username, Email, CreatedAt, PasswordHash FROM Users
            WHERE IsSameName(Username, @name) ORDER BY Username = @name DESC",
            reader => (
                User: new User
                {
                    UserId = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Email = reader.GetString(2),
                    CreatedAt = DatabaseManager.FromDbDate(reader.GetString(3))
                },
                Hash: reader.GetString(4)),
            ("@name", username.Trim()));

        return rows.FirstOrDefault(row => PasswordHelper.VerifyPassword(password, row.Hash)).User;
    }
}
