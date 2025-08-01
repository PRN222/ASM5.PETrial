# PRN222 Solution Generator

## Mô tả
Script PowerShell tự động tạo solution ASP.NET Core Razor Pages với kiến trúc 3-layer (Presentation, Business Logic, Data Access) dành cho môn PRN222.

## Tính năng
- ✅ Tạo solution với 3 projects (Razor Pages + BLL + DAL)
- ✅ Cài đặt các NuGet packages cần thiết
- ✅ Tạo Entity classes từ config
- ✅ Tạo DbContext và Generic Repository
- ✅ Tạo Service interfaces và implementations
- ✅ Authentication với Cookie
- ✅ SignalR Hub
- ✅ Bootstrap UI
- ✅ Scaffold DbContext từ database (tùy chọn)

## Cách sử dụng

### 1. Chuẩn bị
```powershell
# Cài đặt .NET SDK 8.0+
# Cài đặt SQL Server
# Tạo database theo đề bài
```

### 2. Cấu hình
Chỉnh sửa file `config.json` theo đề bài của bạn:
```json
{
  "SolutionName": "PE_PRN222_SU25_TrialTest_TrongLHQE180185",
  "ProjectSettings": {
    "RazorProject": "LionPetManagement_TrongLHQE180185",
    "RepositoriesProject": "LionPetManagement_TrongLHQE180185.Repositories", 
    "ServicesProject": "LionPetManagement_TrongLHQE180185.Services"
  },
  "Database": {
    "ConnectionString": "Server=(local);uid=sa;pwd=11111;database=SU25LionDB;TrustServerCertificate=True",
    "ConnectionStringName": "DefaultConnectionStringDB",
    "DbContextName": "Su25lionDbContext"
  }
}
```

### 3. Chạy script
```powershell
# Chạy với tất cả tính năng
.\Generate-PRN222-Solution.ps1

# Chạy với tùy chọn
.\Generate-PRN222-Solution.ps1 -ConfigPath ".\my-config.json" -TemplateDir ".\my-templates" -SkipScaffold -Verbose
```

### 4. Các tham số
- `-ConfigPath`: Đường dẫn đến file config (mặc định: `.\config.json`)
- `-TemplateDir`: Thư mục chứa template files (mặc định: `.\tmp`)
- `-SkipScaffold`: Bỏ qua scaffold database
- `-Verbose`: Hiển thị thông tin chi tiết

## Cấu trúc thư mục sau khi tạo
```
MySolution/
├── MySolution.sln
├── MyProject/                          # Razor Pages (Presentation Layer)
│   ├── Pages/
│   │   ├── Account/                    # Authentication
│   │   ├── Shared/                     # Layout, ViewImports, ViewStart
│   │   └── Index.cshtml
│   ├── Hubs/                          # SignalR Hubs
│   ├── wwwroot/                       # Static files
│   ├── Program.cs                     # Startup configuration
│   └── appsettings.json               # Configuration
├── MyProject.Repositories/            # Data Access Layer
│   ├── Entities/                      # Entity models
│   ├── Repositories/                  # Specific repositories
│   ├── GenericRepository.cs           # Base repository
│   └── MyDbContext.cs                 # DbContext
└── MyProject.Services/                # Business Logic Layer
    ├── Interfaces/                    # Service interfaces
    └── Implementations/               # Service implementations
```

## Template Files (tùy chọn)
Tạo thư mục `tmp` với các file template:
```
tmp/
├── Pages/
│   ├── Shared/
│   │   └── _Layout.cshtml             # Layout với navigation
│   ├── _ViewStart.cshtml              # ViewStart
│   ├── _ViewImports.cshtml            # ViewImports
│   └── Index.cshtml                   # Home page
├── appsettings.json                   # App settings template
└── Program.cs                         # Program.cs template
```

Template files sử dụng placeholders:
- `{{RazorProject}}` - Tên Razor project
- `{{RepositoriesProject}}` - Tên Repositories project  
- `{{ServicesProject}}` - Tên Services project
- `{{DbContextName}}` - Tên DbContext
- `{{ConnectionStringName}}` - Tên connection string

## Sau khi tạo xong

### 1. Kiểm tra build
```powershell
dotnet build MySolution.sln
```

### 2. Chạy ứng dụng
```powershell
dotnet run --project MyProject
```

### 3. Login mặc định
- Email: `admin@admin.com`
- Password: `admin`

### 4. Các bước tiếp theo
1. Review và update entity models
2. Configure DbContext relationships
3. Implement authentication logic
4. Add CRUD pages cho entities
5. Test SignalR functionality

## Xử lý lỗi thường gặp

### Lỗi build
```powershell
# Restore packages
dotnet restore

# Clean và rebuild
dotnet clean
dotnet build
```

### Lỗi database
```powershell
# Check connection string
# Tạo database nếu chưa có
# Update-Database nếu dùng migrations
```

### Lỗi authentication
- Kiểm tra Cookie configuration trong Program.cs
- Kiểm tra authentication logic trong Login.cshtml.cs

## Ví dụ config cho các đề bài khác nhau

### PE PRN222 - Pet Management
```json
{
  "SolutionName": "PE_PRN222_SU25_PetManagement",
  "ProjectSettings": {
    "RazorProject": "PetManagement",
    "RepositoriesProject": "PetManagement.Repositories",
    "ServicesProject": "PetManagement.Services"
  },
  "Database": {
    "ConnectionString": "Server=(local);Database=PetDB;Trusted_Connection=true;",
    "DbContextName": "PetDbContext"
  }
}
```

### Assignment - Library Management  
```json
{
  "SolutionName": "Assignment_LibraryManagement",
  "ProjectSettings": {
    "RazorProject": "LibraryManagement",
    "RepositoriesProject": "LibraryManagement.Repositories",
    "ServicesProject": "LibraryManagement.Services"  
  },
  "Database": {
    "ConnectionString": "Server=(local);Database=LibraryDB;Trusted_Connection=true;",
    "DbContextName": "LibraryDbContext"
  }
}
```

## Liên hệ
Script được tạo bởi GitHub Copilot Assistant để hỗ trợ sinh viên FPT môn PRN222.
