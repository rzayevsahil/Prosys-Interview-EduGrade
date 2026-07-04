# EduGrade Management System

## 🇬🇧 English

EduGrade is a comprehensive, role-based educational management system designed to streamline the administration of lessons, teachers, students, and examinations. Built with a modern Clean Architecture pattern on the backend and a dynamic Angular application on the frontend, it provides secure and efficient workflows for different types of users.

### 👥 Roles & Permissions
The system uses granular Role-Based Access Control (RBAC). Here is how each role functions and what they are authorized to do:

1. **Admin**
   - **Access Level:** Full System Control.
   - **Permissions:** Can create, edit, view, and delete anything in the system (Lessons, Teachers, Students, Exams).
   - **Special Access:** Only the Admin can view the **System Audit Logs**, which track all user actions (who logged in, what data was updated/deleted).

2. **Teacher**
   - **Access Level:** Academic Management.
   - **Permissions:** Can manage their own assigned lessons and students. Can add or update exam grades for the students enrolled in their courses. 
   - **Restrictions:** Cannot view System Logs, cannot modify other teachers' data, and cannot alter global system configurations.

3. **Student**
   - **Access Level:** Read-Only / Personal View.
   - **Permissions:** Can view their own profile, see the lessons they are enrolled in, and check their exam results and overall average score.
   - **Restrictions:** Cannot edit any academic records, cannot view other students' grades, and has no access to administrative features.

### ⚙️ Core Workflow
The system is built around a logical academic flow:
1. **User Management:** Admin creates Teachers and Students.
2. **Course Creation:** Admin or Teachers create Lessons and assign a Teacher to them.
3. **Enrollment:** Students are enrolled into specific Lessons.
4. **Grading (Exams):** A Teacher can only record exam scores for students who are actively enrolled in their assigned lessons. This ensures strict data integrity and role isolation.

### 🌟 Features
- **Role-Based Access Control (RBAC)**: Distinct permissions and views for `Admin`, `Teacher`, and `Student` roles. Strict data isolation ensures students only see their own grades and enrolled lessons.
- **Dashboard & Analytics**: Real-time insights, score tracking, and system audit logs. (Audit logs and metrics restricted to Admin).
- **User Management & Profiles**: Add, update, and manage student and teacher profiles. Authenticated users can manage their own personal profile and update passwords.
- **Academic Management**: Course/Lesson creation, assigning students to lessons, and tracking exams and grading.
- **Security & Stability**: JWT-based authentication with granular permission checks. Automatic session management with a 401 interceptor for secure auto-logouts. Unified API responses using a standardized `Result Pattern`.
- **Responsive UI**: A modern, glassmorphism-inspired beautiful interface built with Angular, featuring password visibility toggles and dynamic score badges.

### 🔑 Default Credentials & Seed Data
To make testing fast and easy, the project includes an automated seed process. Once the database is created, the system can be populated with sample roles, claims, teachers, students, lessons, and exams (this can be triggered via Swagger at `POST /api/auth/seed`).

**Test Accounts:**
- **Admin**: Username: `admin` | Password: `Admin123!`
- **Teacher**: Username: `aynur.aliyeva@edugrade.com` | Password: `Password123!`
- **Student**: Username: `10001` or `10001@edugrade.com` | Password: `Password123!` (Try numbers up to 10010)

*Note: Teachers log in using their email addresses. Students can log in using either their unique Student Numbers or their institutional email addresses.*

### 🛠️ Technologies & Versions

**Backend:**
- **.NET SDK:** `9.0`
- **Framework:** `ASP.NET Core Web API`
- **Architecture:** Clean Architecture (Domain, Application, Infrastructure, API layers)
- **Design Patterns:** `Repository Pattern` & `Unit of Work (UoW)`
- **ORM & Database:** `Entity Framework Core 9.0.0` with `SQL Server`
- **Validation & Mapping:** `FluentValidation.AspNetCore 11.3.1`, `AutoMapper`
- **API Documentation:** `Swagger / OpenAPI`
- **Authentication:** `JWT Bearer Tokens`

**Frontend:**
- **Framework:** `Angular 21.2.0`
- **Language:** `TypeScript 5.9.2`
- **Styling:** Vanilla CSS (Glassmorphism & Modern UI)
- **Notifications:** `ngx-toastr 20.0.5`

### 🚀 How to Run the Project

#### 1. Backend (API) Setup
1. Ensure you have **.NET 9 SDK** and **SQL Server** (e.g., SQLEXPRESS) installed.
2. Open a terminal and navigate to the API directory:
   ```bash
   cd src/EduGrade.API
   ```
3. Restore dependencies:
   ```bash
   dotnet restore
   ```
4. (Optional) Check `appsettings.json` to verify the `DefaultConnection` string points to your local SQL Server instance.
5. Run the application:
   ```bash
   dotnet run
   ```
   *The API will start and Swagger UI will be available for endpoint exploration.*

#### 2. Frontend (UI) Setup
1. Ensure you have **Node.js** (v18+) and **npm** installed.
2. Open a new terminal and navigate to the UI directory:
   ```bash
   cd EduGrade.UI
   ```
3. Install dependencies:
   ```bash
   npm install
   ```
4. Start the development server:
   ```bash
   npm start
   ```
5. Open your browser and navigate to `http://localhost:4200`.

---

## 🇦🇿 Azərbaycan Dili

EduGrade, dərslərin, müəllimlərin, tələbələrin və imtahanların idarə edilməsini asanlaşdırmaq üçün dizayn edilmiş hərtərəfli və rollara əsaslanan təhsil idarəetmə sistemidir. Arxa planda müasir Clean Architecture (Təmiz Arxitektura) nümunəsi, ön planda isə dinamik Angular tətbiqi ilə qurulmuş bu sistem fərqli istifadəçi tipləri üçün təhlükəsiz və səmərəli iş axını təmin edir.

### 👥 Rollar və İcazələr (Yetkilər)
Sistem xüsusi Rollara Əsaslanan İdarəetmə (RBAC) məntiqi ilə işləyir. Hər bir rolun fəaliyyət dairəsi və hüquqları aşağıdakı kimidir:

1. **Admin**
   - **Giriş Səviyyəsi:** Sistemə Tam Nəzarət.
   - **İcazələr:** Sistemdəki hər şeyi (Dərslər, Müəllimlər, Tələbələr, İmtahanlar) yarada, redaktə edə, oxuya və silə bilər.
   - **Xüsusi İcazə:** Yalnız Admin istifadəçiləri bütün istifadəçi fəaliyyətlərini (kimin daxil olduğunu, nəyin silinib-dəyişdirildiyini) izləyən **Sistem Fəaliyyət Jurnallarına (Audit Logs)** baxa bilər.

2. **Müəllim (Teacher)**
   - **Giriş Səviyyəsi:** Akademik İdarəetmə.
   - **İcazələr:** Yalnız özlərinə təyin olunmuş dərsləri və həmin dərslərdəki tələbələri idarə edə bilərlər. Öz tələbələrinə imtahan qiymətləri yaza və ya onları yeniləyə bilərlər.
   - **Məhdudiyyətlər:** Sistem jurnallarına (Audit Logs) baxa bilməzlər, digər müəllimlərin məlumatlarına müdaxilə edə bilməzlər və sistemin ümumi tənzimləmələrini dəyişə bilməzlər.

3. **Tələbə (Student)**
   - **Giriş Səviyyəsi:** Yalnız Oxuma / Şəxsi Ekran.
   - **İcazələr:** Yalnız öz profil məlumatlarına baxa, qeydiyyatdan keçdikləri dərsləri görə və öz imtahan nəticələrini (eləcə də ümumi orta qiymətlərini) izləyə bilərlər.
   - **Məhdudiyyətlər:** Heç bir akademik məlumatı redaktə edə bilməzlər, digər tələbələrin qiymətlərini görə bilməzlər və admin panellərinə giriş hüquqları yoxdur.

### ⚙️ Əsas İş Axını
Sistem məntiqi bir akademik ardıcıllıq üzərində qurulmuşdur:
1. **İstifadəçi İdarəetməsi:** Admin sistemə Müəllim və Tələbələri əlavə edir.
2. **Dərs Yaradılması:** Admin və ya Müəllimlər Dərslər (Lessons) yaradır və müəllim təyin edirlər.
3. **Qeydiyyat:** Tələbələr müvafiq dərslərə qeydiyyatdan keçirilir.
4. **İmtahan Qiymətləndirməsi:** Müəllim **yalnız və yalnız** öz dərsinə qeydiyyatdan keçmiş tələbələr üçün imtahan qiyməti yaza bilər. Bu isə məlumatların dəqiqliyini və rolların təhlükəsizliyini təmin edir.

### 🌟 Xüsusiyyətlər
- **Rollara Əsaslanan İdarəetmə (RBAC)**: `Admin`, `Müəllim` (Teacher) və `Tələbə` (Student) rolları üçün xüsusi icazələr və ekranlar. Qatı məlumat izolyasiyası sayəsində tələbələr yalnız öz dərslərini və qiymətlərini görə bilərlər.
- **İdarə Paneli (Dashboard)**: Real vaxt statistikaları, qiymət izləmə və sistem fəaliyyət jurnalları (Audit Logs). (Audit jurnalları və həssas metriklər yalnız Adminlər üçündür).
- **İstifadəçi və Profil İdarəetməsi**: Tələbə və müəllim profillərinin əlavə edilməsi, yenilənməsi və idarə olunması. İstifadəçilər öz profillərinə daxil olub şəxsi məlumatlarını və şifrələrini yeniləyə bilərlər.
- **Akademik İdarəetmə**: Dərs/Kurs yaradılması, tələbələrin dərslərə qeydiyyatı, imtahanların və qiymətləndirmələrin izlənməsi.
- **Təhlükəsizlik və Stabillik**: Detallı icazə yoxlamaları ilə JWT əsaslı autentifikasiya. 401 interceptor sayəsində vaxtı bitmiş sessiyalar üçün avtomatik və təhlükəsiz çıxış (logout). `Result Pattern` istifadə edərək standartlaşdırılmış API cavabları.
- **Müasir UI**: Angular ilə qurulmuş, Glassmorphism dizayn üslublu gözəl və responsiv interfeys, şifrə göstər/gizlət funksiyası və dinamik qiymət rəngləndirmələri.

### 🔑 Standart Giriş Məlumatları və Test Dataları (Seed Data)
Layihəni ilk dəfə işə saldıqda sistemi asanlıqla test edə bilməyiniz üçün avtomatik nümunə (seed) məlumatları yaradılır. Rollar, müəllimlər, tələbələr, dərslər və imtahan qiymətləri verilənlər bazasına yüklənir (bunu Swagger vasitəsilə `POST /api/auth/seed` endpoint-i ilə də etmək mümkündür).

**Test Hesabları:**
- **Admin**: İstifadəçi adı: `admin` | Şifrə: `Admin123!`
- **Müəllim (Teacher)**: İstifadəçi adı: `aynur.aliyeva@edugrade.com` | Şifrə: `Password123!`
- **Tələbə (Student)**: İstifadəçi adı: `10001` və ya `10001@edugrade.com` | Şifrə: `Password123!` (10010-a qədər digər nömrələri də yoxlaya bilərsiniz)

*Qeyd: Müəllimlər sistemə e-poçt ünvanları ilə daxil olurlar. Tələbələr isə həm öz Tələbə Nömrələri (Student Number), həm də qurumsal e-poçtları (məs. 10001@edugrade.com) ilə giriş edə bilərlər.*

### 🛠️ Texnologiyalar və Versiyalar

**Arxa Plan (Backend):**
- **.NET SDK:** `9.0`
- **Framework:** `ASP.NET Core Web API`
- **Arxitektura:** Clean Architecture (Domain, Application, Infrastructure, API təbəqələri)
- **Dizayn Şablonları:** `Repository Pattern` və `Unit of Work (UoW)`
- **ORM və Baza:** `Entity Framework Core 9.0.0` və `SQL Server`
- **Validasiya və Mapping:** `FluentValidation.AspNetCore 11.3.1`, `AutoMapper`
- **API Sənədləşdirməsi:** `Swagger / OpenAPI`
- **Autentifikasiya:** `JWT Bearer Tokens`

**Ön Plan (Frontend):**
- **Framework:** `Angular 21.2.0`
- **Dil:** `TypeScript 5.9.2`
- **Stil:** Vanilla CSS (Glassmorphism & Müasir UI)
- **Bildirişlər:** `ngx-toastr 20.0.5`

### 🚀 Proyekti Necə İşə Salmalı

#### 1. Arxa Plan (API) Quraşdırılması
1. Kompüterinizdə **.NET 9 SDK** və **SQL Server** (məsələn, SQLEXPRESS) quraşdırıldığına əmin olun.
2. Terminalı açın və API qovluğuna keçid edin:
   ```bash
   cd src/EduGrade.API
   ```
3. Asılılıqları yükləyin:
   ```bash
   dotnet restore
   ```
4. (Opsional) `appsettings.json` faylına daxil olaraq `DefaultConnection` sətrinin sizin lokal SQL Server məlumatlarınıza uyğun olduğunu yoxlayın.
5. Tətbiqi işə salın:
   ```bash
   dotnet run
   ```
   *API işə düşəcək və API-ləri test etmək üçün Swagger UI aktiv olacaq.*

#### 2. Ön Plan (UI) Quraşdırılması
1. Kompüterinizdə **Node.js** (v18+) və **npm** quraşdırıldığına əmin olun.
2. Yeni bir terminal açın və UI qovluğuna keçid edin:
   ```bash
   cd EduGrade.UI
   ```
3. Asılılıqları (paketləri) yükləyin:
   ```bash
   npm install
   ```
4. İnkişaf (development) serverini işə salın:
   ```bash
   npm start
   ```
5. Brauzerinizdə `http://localhost:4200` ünvanına daxil olun.
---

## 🇹🇷 Türkçe

EduGrade, derslerin, öğretmenlerin, öğrencilerin ve sınavların yönetimini kolaylaştırmak için tasarlanmış kapsamlı ve rol tabanlı bir eğitim yönetim sistemidir. Arka planda modern Clean Architecture (Temiz Mimari) deseni, ön planda ise dinamik bir Angular uygulaması ile oluşturulmuş bu sistem, farklı kullanıcı tipleri için güvenli ve verimli iş akışları sağlar.

### 👥 Roller ve İzinler (Yetkiler)
Sistem, özel Rol Tabanlı Erişim Kontrolü (RBAC) mantığıyla çalışır. Her bir rolün işlevi ve yetkileri aşağıdaki gibidir:

1. **Admin**
   - **Erişim Seviyesi:** Sisteme Tam Kontrol.
   - **İzinler:** Sistemdeki her şeyi (Dersler, Öğretmenler, Öğrenciler, Sınavlar) oluşturabilir, düzenleyebilir, görüntüleyebilir ve silebilir.
   - **Özel İzin:** Sadece Admin kullanıcıları, tüm kullanıcı faaliyetlerini (kimin giriş yaptığını, nelerin güncellendiğini/silindiğini) izleyen **Sistem Faaliyet Günlüklerini (Audit Logs)** görüntüleyebilir.

2. **Öğretmen (Teacher)**
   - **Erişim Seviyesi:** Akademik Yönetim.
   - **İzinler:** Sadece kendilerine atanan dersleri ve bu derslerdeki öğrencileri yönetebilirler. Kendi öğrencilerine sınav notları girebilir veya mevcut notları güncelleyebilirler.
   - **Kısıtlamalar:** Sistem günlüklerini (Audit Logs) görüntüleyemezler, diğer öğretmenlerin verilerine müdahale edemezler ve sistemin genel yapılandırmasını değiştiremezler.

3. **Öğrenci (Student)**
   - **Erişim Seviyesi:** Sadece Okuma / Kişisel Ekran.
   - **İzinler:** Sadece kendi profil bilgilerini görüntüleyebilir, kayıtlı oldukları dersleri görebilir ve kendi sınav sonuçlarını (ayrıca genel not ortalamalarını) takip edebilirler.
   - **Kısıtlamalar:** Hiçbir akademik veriyi düzenleyemezler, diğer öğrencilerin notlarını göremezler ve yönetim panellerine erişim hakları yoktur.

### ⚙️ Temel İş Akışı
Sistem mantıksal bir akademik sıralama üzerine kurulmuştur:
1. **Kullanıcı Yönetimi:** Admin sisteme Öğretmen ve Öğrencileri ekler.
2. **Ders Oluşturma:** Admin veya Öğretmenler Dersleri (Lessons) oluşturur ve bir öğretmen atar.
3. **Kayıt:** Öğrenciler ilgili derslere kaydedilir.
4. **Sınav Değerlendirmesi:** Öğretmen **sadece ve sadece** kendi dersine kayıtlı öğrenciler için sınav notu girebilir. Bu durum veri doğruluğunu ve rol güvenliğini sağlar.

### 🌟 Özellikler
- **Rol Tabanlı Erişim Kontrolü (RBAC)**: `Admin`, `Öğretmen` ve `Öğrenci` rolleri için özel izinler ve ekranlar. Sıkı veri izolasyonu sayesinde öğrenciler sadece kendi derslerini ve notlarını görebilirler.
- **Yönetim Paneli (Dashboard)**: Gerçek zamanlı istatistikler, not takibi ve sistem faaliyet günlükleri (Audit Logs). (Audit günlükleri ve hassas metrikler sadece Adminler içindir).
- **Kullanıcı ve Profil Yönetimi**: Öğrenci ve öğretmen profillerinin eklenmesi, güncellenmesi ve yönetilmesi. Kullanıcılar kendi profillerine giriş yapıp kişisel bilgilerini ve şifrelerini güncelleyebilirler.
- **Akademik Yönetim**: Ders/Kurs oluşturma, öğrencilerin derslere kaydı, sınavların ve değerlendirmelerin takibi.
- **Güvenlik ve Kararlılık**: Detaylı izin kontrolleriyle JWT tabanlı kimlik doğrulama. **Refresh Token** mimarisi sayesinde kesintisiz ve güvenli oturum yönetimi. Standartlaştırılmış API yanıtları için `Result Pattern` kullanımı.
- **Modern UI**: Angular ile oluşturulmuş, Glassmorphism tasarım stiline sahip şık ve duyarlı (responsive) arayüz, şifre göster/gizle işlevi ve dinamik not renklendirmeleri.

### 🔑 Standart Giriş Bilgileri ve Test Verileri (Seed Data)
Projeyi ilk kez çalıştırdığınızda sistemi kolayca test edebilmeniz için otomatik örnek (seed) veriler oluşturulur. Roller, öğretmenler, öğrenciler, dersler ve sınav notları veritabanına yüklenir (bu işlem Swagger üzerinden `POST /api/auth/seed` endpoint'i ile de tetiklenebilir).

**Test Hesapları:**
- **Admin**: Kullanıcı adı: `admin` | Şifre: `Admin123!`
- **Öğretmen (Teacher)**: Kullanıcı adı: `aynur.aliyeva@edugrade.com` | Şifre: `Password123!`
- **Öğrenci (Student)**: Kullanıcı adı: `10001` veya `10001@edugrade.com` | Şifre: `Password123!` (10010'a kadar olan diğer numaraları da deneyebilirsiniz)

*Not: Öğretmenler sisteme e-posta adresleriyle giriş yaparlar. Öğrenciler ise hem kendi Öğrenci Numaraları (Student Number) hem de kurumsal e-postaları (örn. 10001@edugrade.com) ile giriş yapabilirler.*

### 🛠️ Teknolojiler ve Sürümler

**Arka Plan (Backend):**
- **.NET SDK:** `9.0`
- **Framework:** `ASP.NET Core Web API`
- **Mimari:** Clean Architecture (Domain, Application, Infrastructure, API katmanları)
- **Tasarım Kalıpları:** `Repository Pattern` ve `Unit of Work (UoW)`
- **ORM ve Veritabanı:** `Entity Framework Core 9.0.0` ve `SQL Server`
- **Doğrulama ve Eşleme:** `FluentValidation.AspNetCore 11.3.1`, `AutoMapper`
- **API Belgelendirmesi:** `Swagger / OpenAPI`
- **Kimlik Doğrulama:** `JWT Bearer Tokens` & `Refresh Tokens`

**Ön Plan (Frontend):**
- **Framework:** `Angular 21.2.0`
- **Dil:** `TypeScript 5.9.2`
- **Stil:** Vanilla CSS (Glassmorphism & Modern UI)
- **Bildirimler:** `ngx-toastr 20.0.5`

### 🚀 Proje Nasıl Çalıştırılır

#### 1. Arka Plan (API) Kurulumu
1. Bilgisayarınızda **.NET 9 SDK** ve **SQL Server** (örn. SQLEXPRESS) kurulu olduğundan emin olun.
2. Terminali açın ve API klasörüne gidin:
   ```bash
   cd src/EduGrade.API
   ```
3. Bağımlılıkları yükleyin:
   ```bash
   dotnet restore
   ```
4. (İsteğe Bağlı) `appsettings.json` dosyasına girerek `DefaultConnection` satırının yerel SQL Server bilgilerinize uygun olduğunu doğrulayın.
5. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```
   *API çalışmaya başlayacak ve API'leri test etmek için Swagger UI aktif olacaktır.*

#### 2. Ön Plan (UI) Kurulumu
1. Bilgisayarınızda **Node.js** (v18+) ve **npm** kurulu olduğundan emin olun.
2. Yeni bir terminal açın ve UI klasörüne gidin:
   ```bash
   cd EduGrade.UI
   ```
3. Bağımlılıkları (paketleri) yükleyin:
   ```bash
   npm install
   ```
4. Geliştirme (development) sunucusunu başlatın:
   ```bash
   npm start
   ```
5. Tarayıcınızda `http://localhost:4200` adresine gidin.
