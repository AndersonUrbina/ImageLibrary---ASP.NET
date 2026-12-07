# ImageLibrary

## Overview

ImageLibrary is an ASP.NET Core Razor Pages Web application for uploading and viewing images. Users
can upload an image with a title using a validated form, and view all uploaded images in a gallery page.
Metadata is stored in a JSON file, and uploaded images are saved to the server's wwwroot/uploads folder. 

## Features

- Upload images with a title via a form.
- Server-side validation: only .jpg and .png files are allowed, max size 2MB.
- Uploaded files are saved with randomly generated names to avoid collisions and path issues.
- Image metadata (title, filename) stored in data/images.json.
- Gallery page displays all uploaded images as thumbnails with their titles.
- Antiforgery token protection on the upload form.

## Implementation

- Models/ImageRecord.cs defines the image metadata model (FileName, Title).
- Pages/Upload.cshtml and Upload.cshtml.cs handle the upload form, validation, file saving, and JSON metadata persistence.
- Pages/Gallery.cshtml and Gallery.cshtml.cs load image metadata from JSON and render thumbnails.
- data/images.json stores metadata for all uploaded images.
- wwwroot/uploads/ stores the actual uploaded image files.

## How to Run

1. Clone the repository.
2. Navigate to the project folder: cd ImageLibrary
3. Run the application: dotnet run
4. Navigate to /Upload to upload an image, or /Gallery to view uploaded images.

## Screenshots

## Screenshots

**Upload Form**
![Upload page](Screenshots/Upload_page.png)

**Gallery Page**
![Gallery page](Screenshots/Gallery_page.png)

## Technologies

- C#
- ASP.NET Core Razor Pages
- JSON
- File I/O
- Antiforgery / CSRF protection