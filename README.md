# Kyanite

A simple, versatile work management tool designed for personal use, featuring multiplatform support and seamless data synchronization.

> **Note:** This project is currently in the early stages of development.

<img width="1020" height="600" alt="kyanite interface" src="https://github.com/user-attachments/assets/373c3f71-e482-47f7-bfee-eaa63060e0d9" />

## Features (v0.2.0)

Within the app there's a possibility of creating different types of modules, which include:
- Notes (Markdown supported)
- Kanban Board
- To-Do List
- Reminders
- Activity Tracker

## Installation

To install on Windows head over [here](https://github.com/Qzername/Kyanite/releases/tag/v0.2.0) to download the exe.

For installation on NixOS, import the package from this flake and add it to your config.

## Build from source

To build the desktop app from source you can use the following command, make sure you have dotnet installed and available in your path. If you are using nix, you can enter a dev shell to get it by running `nix develop` in the cloned repo.

```bash
dotnet build --project App/Kyanite.Desktop/Kyanite.Desktop.csproj
```

## Data Synchronization

One of the core goals of the app is to provide easy-to-use data synchronization. Currently supported storage options are:
- Local Database
- Files
- Google Drive - The database is uploaded to Google Drive on each sync.

## Roadmap (v0.3.0)

Currently, we don't have a clear roadmap for the v0.3 release, although we are certain that we want to implement a calendar module and an option for automatic sync between devices using a self-hostable solution. The rest is to be determined.

## Contributing

Thank you for taking interest in this project. If you want to help out with the development, check out [CONTRIBUTING.md](https://github.com/Qzername/Kyanite/blob/main/CONTRIBUTING.md).
