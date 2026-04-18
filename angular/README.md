# DocGenerator — Angular Frontend

A clean, production-ready Angular 17 frontend for the DocGenerator API.

## Design

- **Font**: Playfair Display (headings) + DM Sans (body)
- **Color**: Forest green accent (`#2f6a4f`) on warm off-white (`#f7f6f3`)
- **Style**: Refined editorial — clean cards, document previews, smooth skeleton loaders

## Pages

| Route | Description |
|---|---|
| `/login` | Email + password login |
| `/register` | New account sign-up |
| `/templates` | Browse all available templates |
| `/templates/:id` | Fill in template fields → save as document |
| `/my-templates` | Your saved documents |
| `/my-templates/:id` | View, edit, download PDF, or delete a document |
| `/profile` | User profile + logout |

## Quick Start

### 1. Prerequisites
- Node.js 18+
- Angular CLI 17: `npm install -g @angular/cli`

### 2. Install
```bash
npm install
```

### 3. Configure API URL
Edit `src/environments/environment.ts`:
```ts
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7000',   // ← your API base URL
};
```

### 4. Run
```bash
ng serve
```
Open http://localhost:4200

### 5. Build for production
```bash
ng build
```

## Project Structure

```
src/
├── app/
│   ├── components/
│   │   ├── navbar/           # Sticky top navbar with profile avatar
│   │   ├── login/            # Login + Register pages
│   │   ├── templates/        # Available templates grid
│   │   ├── template-detail/  # Fill fields → live preview → save
│   │   ├── my-templates/     # User's documents list
│   │   ├── document-detail/  # View/edit/download/delete document
│   │   └── profile/          # User profile page
│   ├── guards/
│   │   ├── auth.guard.ts     # Route protection
│   │   └── auth.interceptor.ts # Adds Bearer token to all requests
│   ├── models/
│   │   └── models.ts         # TypeScript interfaces matching API schema
│   ├── services/
│   │   ├── auth.service.ts   # Login, register, token management
│   │   ├── template.service.ts
│   │   ├── document.service.ts
│   │   └── user.service.ts
│   ├── app.routes.ts         # Lazy-loaded routes
│   └── app.config.ts         # App providers (router, http, animations)
├── environments/
│   ├── environment.ts        # Dev: set your API URL here
│   └── environment.prod.ts
├── styles.scss               # Global design tokens + shared components
└── index.html                # Google Fonts loaded here
```

## Template Fields Format

Templates use `{{fieldName}}` placeholders in their `content`.
The `fieldsJson` field should be a JSON array:

```json
[
  { "name": "fullName", "label": "Full Name" },
  { "name": "dueDate",  "label": "Due Date"  }
]
```

The frontend auto-parses this, renders the form fields, and replaces
placeholders in the live document preview as the user types.

## Auth Flow

1. `POST /api/Account/Login` → receives `{ token, user }`
2. Token stored in `localStorage` as `dg_token`
3. `authInterceptor` automatically attaches `Authorization: Bearer <token>` to every request
4. `authGuard` redirects unauthenticated users to `/login`
