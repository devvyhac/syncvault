# SyncVault Web UI

This folder contains the React-based SyncVault web client.

## Setup

```bash
cd src/Client/Web
npm install
npm run dev
```

The app will run in development mode at `http://localhost:4173` and proxies API requests to `http://localhost:5000`.

## Project structure

- `index.html` - entry HTML
- `src/main.jsx` - React entry point
- `src/App.jsx` - router and page layout
- `src/routes` - login, register, home, and 404 pages
- `src/styles/global.css` - global visual theme

## Notes

- Authentication forms are wired to `/api/auth/login` and `/api/auth/register`.
- The web client uses modern animations from `framer-motion` and icons from `react-icons`.
