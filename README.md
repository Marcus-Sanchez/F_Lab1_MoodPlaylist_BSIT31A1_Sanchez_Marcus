# 🎵 MoodPlaylist - YouTube Song Organizer by Mood

A Spotify-like playlist application that allows users to create and organize YouTube songs by mood categories.

## 📋 Assignment Details

**Course:** IT Elective 2  
**Assignment:** PF_LAB1  
**Student:** Marcus Aldrin Sanchez  
**Section:** BSIT31A1  

## 🏗️ Project Structure

This project follows a clean architecture pattern with separate concerns:

### Projects
- **F_Lab1_MoodPlaylist_BSIT31A1_Sanchez_MarcusAldrin** (Main Web Application)
- **MoodPlaylist.SQLite.Repository** (Data Access Layer)
- **MoodPlaylist.SQLite.Services** (Business Logic Layer)

### Architecture Pattern
- Repository Pattern with Generic Repository
- Dependency Injection
- Entity Framework Core with SQLite
- ASP.NET Core MVC

## ✨ Features

### 🎭 Mood Categories
- **Happy** - Uplifting and joyful songs
- **Sad** - Melancholic and emotional songs  
- **Energetic** - High-energy and motivational songs
- **Relaxed** - Calm and soothing songs
- **Romantic** - Love songs and romantic ballads

### 🎵 Song Management
- Add YouTube songs with URLs
- Categorize by mood
- Search functionality
- YouTube URL validation
- Recent songs tracking

### 📜 Playlist Management
- Create custom playlists
- Add/remove songs from playlists
- Mood-based playlist categorization
- Public/Private playlist settings
- Playlist ordering and management

### 🖥️ User Interface
- Modern Bootstrap 5 UI
- Responsive design
- Mood-based color coding
- Dashboard with statistics
- Easy navigation between features

## 🛠️ Technology Stack

- **Backend:** ASP.NET Core 8.0 MVC
- **Database:** SQLite with Entity Framework Core
- **Frontend:** Bootstrap 5, HTML5, CSS3
- **Pattern:** Repository Pattern with Services
- **Architecture:** Clean Architecture principles

## 📁 Database Schema

### Models
- **Mood** - Mood categories with color coding
- **Song** - YouTube songs with metadata  
- **Playlist** - Song collections
- **PlaylistSong** - Many-to-many relationship with ordering

### Relationships
- Songs can have one Mood (optional)
- Playlists can have one Mood (optional)
- Playlists contain multiple Songs through PlaylistSong junction table

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code

### Running the Application

1. **Clone the repository:**
   ```bash
   git clone [repository-url]
   cd F_Lab1_MoodPlaylist_BSIT31A1_Sanchez_MarcusAldrin
   ```

2. **Restore packages:**
   ```bash
   dotnet restore
   ```

3. **Update database:**
   ```bash
   dotnet ef database update --project MoodPlaylist.SQLite.Repository --startup-project F_Lab1_MoodPlaylist_BSIT31A1_Sanchez_MarcusAldrin
   ```

4. **Run the application:**
   ```bash
   dotnet run --project F_Lab1_MoodPlaylist_BSIT31A1_Sanchez_MarcusAldrin
   ```

5. **Open browser to:** `http://localhost:5052`

## 📊 Dashboard Features

- **Statistics Cards:** View total songs, playlists, and available moods
- **Mood Browser:** Quick access to songs by mood category
- **Recent Songs:** Display of recently added songs
- **Quick Actions:** Easy access to create new songs and playlists

## 🎯 Assignment Requirements Completed

✅ **Repository Project:** MoodPlaylist.SQLite.Repository  
✅ **Services Project:** MoodPlaylist.SQLite.Services  
✅ **Models Transfer:** All models moved to Repository project (except ErrorModel)  
✅ **Services Transfer:** All services moved to Services project  
✅ **Missing Pages:** All CRUD operations implemented  
✅ **YouTube Integration:** URL validation and linking  
✅ **Mood Tagging:** Complete mood system implementation  
✅ **Repository Pattern:** Proper naming convention followed  
✅ **Git Repository:** Initialized with development branch  
✅ **Individual Work:** Personalized with unique styling and features  

## 🌟 Additional Features

- **YouTube URL Validation:** Ensures valid YouTube links
- **Search Functionality:** Find songs by title or artist
- **Mood-based Filtering:** Filter songs and playlists by mood
- **Responsive Design:** Works on desktop and mobile
- **Color-coded Moods:** Visual mood identification
- **Success/Error Notifications:** User-friendly feedback
- **Clean UI:** Professional Spotify-like design

## 🔧 Development

### Adding New Moods
1. Use Entity Framework migrations to add new mood data
2. Moods are automatically seeded with default categories

### Adding New Features
1. Create models in Repository project
2. Add repository interfaces and implementations
3. Create service interfaces and implementations
4. Add controllers and views in main project
5. Update dependency injection in Program.cs

## 📝 Notes

- The application uses SQLite for easy development and deployment
- All YouTube URLs are validated before saving
- The development branch contains the latest features
- Following clean architecture principles for maintainability
- Comprehensive error handling and user feedback

## 🎉 Conclusion

This MoodPlaylist application demonstrates a complete ASP.NET Core MVC application with proper architecture, clean code practices, and modern UI design. It successfully implements all assignment requirements while providing a great user experience for organizing YouTube music by mood.

---
**Developed by:** Marcus Aldrin Sanchez  
**Section:** BSIT31A1  
**Course:** IT Elective 2
