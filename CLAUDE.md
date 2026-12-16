# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Architecture

This project uses Contensive patterns and follows the contensive architecture and patterns
- [Contensive Architecture](https://raw.githubusercontent.com/contensive/Contensive5/refs/heads/main/README.md)

## Project Overview

Dev Tools is a Contensive addon collection containing two admin/developer tools:

1. **File Manager** - Admin-only tool for browsing, uploading, and deleting files across Contensive file systems (CDN, WWW, temp, private)
2. **Manual Query** - Developer-only tool for executing SQL queries against the database with result display and query history

Both tools present security risks if left installed permanently. The collection includes an **Auto-Uninstall Monitor** process addon that automatically deletes the entire collection from the database 4 hours after installation.

## Key Design Decisions

- The auto-uninstall uses `ProcessInterval=15` (runs every 15 minutes) and checks the collection's `dateAdded` timestamp
- Deletion order is FK-safe: Portal Features -> Navigator Entries -> Addons -> Collection record
- Reinstalling resets the 4-hour clock (fresh `dateAdded`)
- The `Constants.ExpirationHours` value controls the timeout (default: 4.0 hours)

## Build

```
scripts\build.ps1 -Configuration Release -DeployType local
```
