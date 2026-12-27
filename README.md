# 📝 HappyBlog — ASP.NET Core MVC Blog Application

HappyBlog is a full-stack blogging web application built using **ASP.NET Core MVC (.NET 9)**, **Entity Framework Core (Code First)**, and **Microsoft SQL Server**.

The application allows users to browse blog posts, explore categories, and participate in discussions through comments. Administrators have access to dedicated management features for blog posts, categories, and user roles.

The project follows a clean MVC architecture and uses **ASP.NET Core Identity** for authentication and role-based authorization.

This project was initially developed as part of a **Full Stack Developer Internship at Qralink Technologies Pvt. Ltd.** and has since been enhanced with additional features.

---

## ✨ Features

### 🔐 Authentication & Authorization
- User registration, login, and logout using ASP.NET Core Identity.
- Secure authentication and role-based access control.
- Separate Admin and User roles.
- Only authorized administrators can access management functionality.

### 📰 Blog Post Management
- Create, read, update, and delete blog posts.
- Upload and manage featured images.
- Organize posts using categories.
- Display post details, publishing dates, and authors.

### 🗂️ Category Management
- View all available categories.
- Create new categories.
- Edit category names and descriptions.
- Delete categories when no posts are associated with them.
- Dynamically manage categories instead of relying only on predefined categories.

### 💬 Comment Management
- Authenticated users can comment on blog posts.
- Automatically retrieve the logged-in user's username/email.
- No need for users to manually enter their names.
- Display comments dynamically without refreshing the page using AJAX.

### 👥 Admin User & Role Management
- View registered users.
- View users' current roles.
- Promote normal users to Admin.
- Demote Admin users to normal Users.
- Prevent removal of the last Admin account.
- Prevent administrators from demoting their own account.

### 🎨 UI & User Experience
- Responsive interface using Bootstrap 5.
- Bootswatch **Brite** theme.
- Clean navigation and category filtering.
- Blog cards with featured images and post summaries.
- User-friendly forms and validation messages.

### 🏗️ MVC Architecture
- Separation of concerns using Models, Views, and Controllers.
- Entity Framework Core Code First approach.
- ASP.NET Core Identity integration.
- Reusable Razor layouts and partial views.

---

## 🏛️ Application Architecture
[![Architecture diagram](https://gitdiagram.com/diagram-badge.svg)](https://gitdiagram.com/subhranshusahu05/happyblog_mvc_project?utm_source=readme&utm_medium=badge)
<img width="6328" height="5316" alt="subhranshusahu05-HappyBlog_MVC_Project-diagram" src="https://github.com/user-attachments/assets/993ac248-4a18-48ce-be5d-59522c75048d" />
[![Architecture diagram of subhranshusahu05/happyblog_mvc_project](https://gitdiagram.com/subhranshusahu05/happyblog_mvc_project/diagram.png)](https://gitdiagram.com/subhranshusahu05/happyblog_mvc_project?utm_source=readme&utm_medium=picture)

---

## 🧰 Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 9) |
| Programming Language | C# |
| ORM | Entity Framework Core |
| Database | Microsoft SQL Server |
| Authentication | ASP.NET Core Identity |
| Authorization | Role-Based Authorization |
| Frontend | Razor Views, HTML5, CSS3, JavaScript |
| UI Framework | Bootstrap 5 |
| UI Theme | Bootswatch Brite |
| Client-Side Interaction | jQuery, AJAX |
| Version Control | Git & GitHub |
| IDE | Visual Studio 2022 |

---

## 📁 Project Structure

```text
HappyBlog/
│
├── Controllers/
│   ├── AuthController.cs
│   ├── HomeController.cs
│   ├── PostController.cs
│   ├── CategoryController.cs
│   └── UserController.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Helpers/
│   └── RemoveHtmlTagHelper.cs
│
├── Models/
│   ├── Post.cs
│   ├── Category.cs
│   ├── Comment.cs
│   └── ViewModels/
│
├── Views/
│   ├── Auth/
│   ├── Home/
│   ├── Post/
│   ├── Category/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   │
│   ├── User/
│   │   └── Index.cshtml
│   │
│   └── Shared/
│       ├── _Layout.cshtml
│       ├── _Navbar.cshtml
│       └── _ValidationScriptsPartial.cshtml
│
├── Migrations/
│
├── wwwroot/
│   ├── images/
│   ├── css/
│   ├── js/
│   └── lib/
│
├── appsettings.json
├── Program.cs
└── README.md
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Microsoft SQL Server](https://www.microsoft.com/sql-server)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or Visual Studio Code
- Entity Framework Core CLI tools

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/subhranshusahu05/HappyBlog_MVC_Project.git
cd HappyBlog_MVC_Project/HappyBlog
```

**2. Configure the database connection**

Update the `DefaultConnection` value in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=HappyBlogDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER` with your SQL Server instance.

**3. Apply database migrations**

```bash
dotnet ef database update
```

**4. Run the application**

```bash
dotnet run
```

**5. Open the application**

Navigate to the HTTPS URL displayed in your terminal, usually:

```text
https://localhost:xxxx
```

Register a user account or sign in with an appropriately configured administrator account to explore the application.

---

## 👤 User Roles & Permissions

| Functionality | User | Admin |
|---|:---:|:---:|
| Register and Login | ✅ | ✅ |
| Browse Blog Posts | ✅ | ✅ |
| View Categories | ✅ | ✅ |
| Add Comments | ✅ | ✅ |
| Create Blog Posts | ❌ | ✅ |
| Edit Blog Posts | ❌ | ✅ |
| Delete Blog Posts | ❌ | ✅ |
| Upload Featured Images | ❌ | ✅ |
| Create Categories | ❌ | ✅ |
| Edit Categories | ❌ | ✅ |
| Delete Categories | ❌ | ✅ |
| View Registered Users | ❌ | ✅ |
| Promote Users to Admin | ❌ | ✅ |
| Demote Admin to User | ❌ | ✅ |

---

## 🎥 Project Demonstration

**YouTube Video:** https://youtu.be/sqYiL-EYN6E

---

## 🖼️ Application Screenshots

### Application Interface
<img width="4702" height="5316" alt="01" src="https://github.com/user-attachments/assets/354a717f-88c0-4e7f-a812-36ac744cbf68" />
<img width="4702" height="5316" alt="Manage users and categories" src="https://github.com/user-attachments/assets/f9597c6c-407d-431d-b6fd-06bfd2efe14b" />
<img width="4702" height="5316" alt="Register and Login" src="https://github.com/user-attachments/assets/46a1c877-e0fb-4d47-b01b-a273bdec1c7e" />
<img width="4702" height="5316" alt="Second BlogPost detail and comment functionality" src="https://github.com/user-attachments/assets/bb0b1a95-8a9e-4fe3-82c2-5c8aebf0a661" />
<img width="4702" height="5316" alt="Third Create blogpost create category" src="https://github.com/user-attachments/assets/89a1485b-f3a2-4a85-9eca-57d552aec612" />

### 


---

## 🙏 Acknowledgment

This project was initially developed during my **Full Stack Developer Internship at Qralink Technologies Pvt. Ltd.**

During the internship, I gained practical experience working with C#, ASP.NET Core MVC, ASP.NET Core Web API, Entity Framework Core, Bootstrap, and Microsoft SQL Server.

I continued enhancing HappyBlog independently to strengthen my understanding of full-stack development, authentication, authorization, CRUD operations, and application architecture.

---

## 📄 License

This project is open source and available for educational and learning purposes. Feel free to fork and build upon it.

---

## 📬 Contact

**Subhranshu Sekhar Sahu**

B.Tech — Electronics & Telecommunication Engineering  
Parala Maharaja Engineering College (PMEC)

- GitHub: https://github.com/subhranshusahu05
- LinkedIn: https://www.linkedin.com/in/iamsubhranshusahu/
