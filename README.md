## Deskripsi Project dan Domain
Project ini merupakan REST API sederhana yang digunakan untuk mengelola sistem reservasi salon.
Domain yang digunakan adalah reservasi salon, yang mencakup pengelolaan data pengguna (users), stylist, dan booking layanan.
Tujuan dari sistem ini adalah untuk mempermudah proses pemesanan layanan salon agar lebih terstruktur dan mudah dikelola.

## Teknologi yang Digunakan
Bahasa: C#
Framework: ASP.NET Core Web API
Database: PostgreSQL
Tools:
Visual Studio
pgAdmin 4
Swagger (untuk testing API)

## Instalasi dan Menjalankan Project
1. Clone repository
git clone <link-repository>
2. Buka project di Visual Studio
3. Konfigurasi database
Pastikan PostgreSQL sudah berjalan
Buat database baru (misalnya: salon)
Import file database.sql
4. Setting koneksi di appsettings.json
5. Jalankan project
Klik Run (▶️) dan buka Swagger

## Cara Import Database
1. Buka pgAdmin
2. Pilih database salon
3. Klik kanan → Query Tool
4. Copy isi database.sql
5. Paste → klik Execute

## Format Response API
Success
{
  "status": "success",
  "data": {}
}

Error
{
  "status": "error",
  "message": "Pesan error"
}

## Daftar Endpoint API
### Users
| Method | Endpoint        | Keterangan                |
|--------|---------------|--------------------------|
| GET    | /api/Users    | Ambil semua data users   |
| GET    | /api/Users/{id} | Detail user             |
| POST   | /api/Users    | Tambah user              |
| PUT    | /api/Users/{id} | Update user             |
| DELETE | /api/Users/{id} | Hapus user             |

### Stylist
| Method | Endpoint        | Keterangan               |
|--------|---------------|------------------------|
| GET    | /api/Stylist  | Ambil semua stylist    |

### Booking
| Method | Endpoint        | Keterangan              |
|--------|---------------|------------------------|
| GET    | /api/Booking  | Ambil data booking     |
| POST   | /api/Booking  | Tambah booking         |

## Struktur Database
# Users
id
nama
no_hp
created_at
updated_at

# Stylist
id
nama
keahlian
created_at
updated_at

# Booking
id
tanggal
jam
user_id
stylist_id
created_at
updated_at
Keamanan

## API ini menggunakan parameterized query untuk mencegah SQL Injection.

## Video Presentasi
Link video: https://youtu.be/YaujAvikAaE?si=euw9vHnbMSnGRKB7