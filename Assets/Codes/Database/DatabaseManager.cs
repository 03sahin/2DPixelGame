using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Data;
using Mono.Data.Sqlite; 
using System.IO;
using System;
using System.Security.Cryptography;
using System.Text;

public class DatabaseManager : MonoBehaviour
{
    public static DatabaseManager instance;
    private string dbPath;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeDatabase();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeDatabase()
    {
       
        dbPath = Path.Combine(Application.persistentDataPath, "GameDB.db");

        if (!File.Exists(dbPath))
        {
            using (var connection = new SqliteConnection("Data Source=" + dbPath))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    // ALTIN VE PUAN SÜTUNLARI TABLOYA EKLENDİ
                    command.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Users (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Username TEXT UNIQUE NOT NULL,
                            PasswordHash TEXT NOT NULL,
                            LastLevelReached INTEGER DEFAULT 1,
                            TotalGold INTEGER DEFAULT 0,
                            TotalScore INTEGER DEFAULT 0,
                            RegistrationDate TEXT NOT NULL
                        );
                    ";
                    command.ExecuteNonQuery();
                    Debug.Log("Veritabanı ve güvenli tablo oluşturuldu: " + dbPath);
                }
                connection.Close();
            }
        }
    }

    private string HashPassword(string password)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }

    // --- SADECE GİRİŞ YAPMA MANTIĞI ---
    public int OyuncuGirisYap(string username, string password)
    {
        // 1 = Başarılı, 0 = Şifre Hatalı, -1 = Kullanıcı Bulunamadı
        int result = -1; 

        using (var connection = new SqliteConnection("Data Source=" + dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT PasswordHash, LastLevelReached FROM Users WHERE Username = @username";
                command.Parameters.AddWithValue("@username", username);

                using (IDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read()) 
                    {
                        string storedHash = reader.GetString(0);
                        int lastLevel = reader.GetInt32(1);

                        if (HashPassword(password) == storedHash)
                        {
                            Debug.Log("<color=green>[Database] Giriş Başarılı!</color> Hoş geldin: " + username);
                            PlayerPrefs.SetInt("UlasilanLevel", lastLevel); 
                            result = 1; 
                        }
                        else
                        {
                            result = 0; 
                        }
                    }
                }
            }
            connection.Close();
        }
        return result;
    }

    // --- SADECE YENİ KAYIT MANTIĞI ---
    public bool OyuncuKayitOl(string username, string password)
    {
        bool kayitBasarili = false;

        using (var connection = new SqliteConnection("Data Source=" + dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT Id FROM Users WHERE Username = @username";
                command.Parameters.AddWithValue("@username", username);

                using (IDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Debug.LogWarning("[Database] Bu kullanıcı adı zaten alınmış: " + username);
                        return false; 
                    }
                }

                string passwordHash = HashPassword(password);
                string regDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                command.CommandText = "INSERT INTO Users (Username, PasswordHash, RegistrationDate) VALUES (@username, @passHash, @regDate)";
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@passHash", passwordHash);
                command.Parameters.AddWithValue("@regDate", regDate);
                command.ExecuteNonQuery();

                PlayerPrefs.SetInt("UlasilanLevel", 1); 
                kayitBasarili = true;
            }
            connection.Close();
        }
        return kayitBasarili;
    }

    // --- YENİLENEN İLERLEME, ALTIN VE PUAN KAYDETME FONKSİYONU ---
    public void OyuncuVerisiniGuncelle(string username, int yeniLevel, int eklenenAltin, int eklenenPuan)
    {
        PlayerPrefs.SetInt("UlasilanLevel", yeniLevel);
        PlayerPrefs.Save();

        using (var connection = new SqliteConnection("Data Source=" + dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                // Önce oyuncunun veritabanındaki mevcut durumunu sorgula
                command.CommandText = "SELECT LastLevelReached, TotalGold, TotalScore FROM Users WHERE Username = @username";
                command.Parameters.AddWithValue("@username", username);

                int mevcutUlasilanLevel = 1;
                int mevcutTotalAltin = 0;
                int mevcutTotalPuan = 0;

                using (IDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        mevcutUlasilanLevel = reader.GetInt32(0);
                        mevcutTotalAltin = reader.GetInt32(1);
                        mevcutTotalPuan = reader.GetInt32(2);
                    }
                }

                // Yeni değerleri hesapla (Altın ve puan üst üste eklenir, level ise sadece ileri seviyeyse güncellenir)
                int yeniTotalAltin = mevcutTotalAltin + eklenenAltin;
                int yeniTotalPuan = mevcutTotalPuan + eklenenPuan;
                int kaydedilecekLevel = (yeniLevel > mevcutUlasilanLevel) ? yeniLevel : mevcutUlasilanLevel;

                // Veritabanına tek bir sorguyla yeni verileri işle
                command.CommandText = "UPDATE Users SET LastLevelReached = @yeniLevel, TotalGold = @totalAltin, TotalScore = @totalPuan WHERE Username = @username";
                command.Parameters.Clear(); 
                command.Parameters.AddWithValue("@yeniLevel", kaydedilecekLevel);
                command.Parameters.AddWithValue("@totalAltin", yeniTotalAltin);
                command.Parameters.AddWithValue("@totalPuan", yeniTotalPuan);
                command.Parameters.AddWithValue("@username", username);
                command.ExecuteNonQuery();
                
                Debug.Log($"<color=cyan>[Database]</color> {username} verileri güncellendi. Toplam Altın: {yeniTotalAltin}, Toplam Puan: {yeniTotalPuan}, Ulaşılan Seviye: {kaydedilecekLevel}");
            }
            connection.Close();
        }
    }
}