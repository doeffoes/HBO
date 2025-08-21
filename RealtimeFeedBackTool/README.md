# RealtimeFeedBackTool

Een real-time feedback tool voor educatieve doeleinden, ontwikkeld voor HBO-context.

## Project Structuur

```
RealtimeFeedBackTool/
├── backend-dev/                   # Backend applicatie
│   └── backend-dev/
│       ├── src/                   # TypeScript source code
│       │   ├── Business/          # Business logic
│       │   ├── Controller/        # API controllers
│       │   ├── Data/              # Data access layer
│       │   ├── Database/          # Database configuratie
│       │   ├── Routes/            # API routes
│       │   └── Test/              # Unit en e2e tests
│       ├── package.json
│       └── tsconfig.json
├── frontend-dev/                  # Frontend applicatie
│   └── frontend-dev/
│       ├── src/
│       │   ├── app/               # Angular componenten
│       │   │   ├── Login/         # Login functionaliteit
│       │   │   ├── dashboard/     # Dashboard
│       │   │   ├── Questions/     # Vraag componenten
│       │   │   ├── tests/         # Test management
│       │   │   └── ...            # Andere modules
│       │   └── assets/
│       ├── angular.json
│       └── package.json
└── .gitignore                     # Project-specifieke ignores
```

## Technologieën

### Backend
- **TypeScript**: Hoofdprogrammeertaal
- **Node.js**: Runtime environment
- **Express**: Web framework
- **Dependency Injection**: Container-based architectuur

### Frontend
- **Angular**: Frontend framework
- **TypeScript**: Hoofdprogrammeertaal
- **CSS**: Styling

## Features

- **Authenticatie**: Login en registratie systeem
- **Dashboard**: Overzicht voor studenten en docenten
- **Test Management**: Aanmaken en beheren van tests
- **Real-time Feedback**: Live feedback tijdens tests
- **Gradebook**: Cijfer overzicht
- **Klassen Management**: Beheer van klassen en studenten

## Development

### Backend
```bash
cd backend-dev/backend-dev
npm install
npm run dev
```

### Frontend
```bash
cd frontend-dev/frontend-dev
npm install
ng serve
```

## Testing

Het project bevat uitgebreide tests:
- Unit tests
- E2E tests
- Service tests

```bash
# Backend tests
cd backend-dev/backend-dev
npm test

# Frontend tests
cd frontend-dev/frontend-dev
ng test
```
