# 🔐 Şifrə Yoxlama və Yaratma Konsol Proqramı | Password Strength Checker & Generator (Console App)

---

## 📌 Haqqında | About

**AZ:**  
Bu C# konsol tətbiqi istifadəçiyə:
- Parolunun təhlükəsizliyini yoxlamağa,
- Güclü təsadüfi şifrə yaratmağa,
- Yazılmış şifrələri tarixçədə görməyə
imkan verir.

**EN:**  
This C# console application allows users to:
- Check the strength of a password,
- Generate a strong random password,
- View a history of previously entered/generated passwords.

---

## ⚙️ Funksiyalar | Features

### ✅ Şifrə Gücü Yoxlama | Password Strength Test
- Parolun uzunluğuna, kiçik/böyük hərflərin, rəqəmlərin və xüsusi simvolların sayına əsaslanaraq bal hesablayır.

- Calculates a score based on:
  - Password length  
  - Lowercase letters  
  - Uppercase letters  
  - Digits  
  - Special characters  

### 🔐 Güclü Şifrə Yaratma | Strong Password Generator
- Müxtəlif simvol qruplarından ibarət təsadüfi və güclü parol yaradır.

- Generates secure random passwords using:
  - Lowercase letters  
  - Uppercase letters  
  - Numbers  
  - Special characters

### 📜 Tarixçə | Password History
- `pasdata.txt` faylında bütün şifrələri saxlayır və istifadəçiyə siyahını təqdim edir.

- Saves all tested/created passwords into a `pasdata.txt` file and displays them when requested.

---

### 📋 Menyu | Menu
1. Şifrə gücünü yoxla | Test password strength  
2. Yeni şifrə yarat | Generate a new password  
3. Tarixçəyə bax | View password history  
4. Çıxış | Exit  

---

## 📁 Fayllar | Files

- `Program.cs` – əsas C# kod faylı  
- `pasdata.txt` – şifrə tarixçəsinin saxlandığı fayl  

---

## 👨‍💻 Müəllif | Author

**Ali Süleymanlı**  

---

## 🛠️ Gələcəkdə əlavə edilə bilər | Future Improvements

- 🔑 GUI versiyası (Windows Forms və ya WPF ilə)
- 🌐 Şifrəni online olaraq yoxlama interfeysi
- 📊 Güc dərəcəsinə görə rəngli göstərici (qırmızı/sarı/yaşıl)
- 📋 Clipboard-a avtomatik kopyalama