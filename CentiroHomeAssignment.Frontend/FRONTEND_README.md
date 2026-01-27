# Centiro Order Management - Frontend

A modern Angular application for managing orders with a beautiful Tailwind CSS 4 interface.

## Features

- 📋 **Order List** - View all orders with search, sort, and filter capabilities
- 🔍 **Order Details** - View complete order information including all order lines
- ✏️ **Create/Edit Orders** - Full form with validation for creating and editing orders
- 🗑️ **Delete Orders** - Remove orders with confirmation
- 📱 **Responsive Design** - Works beautifully on all screen sizes
- 🎨 **Modern UI** - Built with Tailwind CSS 4 with custom color themes

## Prerequisites

- Node.js (v20 or higher)
- npm (v11.7.0 or higher)
- Backend API running on http://localhost:5001

## Installation

1. Install dependencies:
```bash
npm install
```

## Development

Start the development server:

```bash
npm start
```

The application will be available at http://localhost:4200

## Build

Build the application for production:

```bash
npm run build
```

## Project Structure

```
src/
├── app/
│   ├── components/
│   │   ├── order-list/          # List view with search and filters
│   │   ├── order-details/       # Detailed order view
│   │   └── order-form/          # Create/Edit order form
│   ├── models/
│   │   └── order.model.ts       # TypeScript interfaces
│   ├── services/
│   │   └── order.service.ts     # HTTP service for API calls
│   ├── app.routes.ts            # Application routing
│   └── app.config.ts            # App configuration
└── styles.css                   # Global styles with Tailwind theme
```

## API Endpoints Used

- `GET /api/orders` - Get all orders
- `GET /api/orders/{orderNumber}` - Get order by number
- `GET /api/orders/customer/{customerNumber}` - Get orders by customer
- `POST /api/orders` - Create new order
- `PUT /api/orders/{orderNumber}` - Update existing order
- `DELETE /api/orders/{orderNumber}` - Delete order

## Styling

The application uses **Tailwind CSS 4** with a custom theme including:

- Custom color palette with primary, success, and danger colors
- Reusable component classes (btn, card, input, label)
- Responsive design utilities
- Modern OKLCH color space for better color consistency

## Key Features by Page

### Order List
- Search by order number, customer name, or customer number
- Sortable columns (click column headers to sort)
- Quick actions: view, edit, delete
- Summary statistics

### Order Details
- Complete order information
- Customer details
- Visual summary cards for totals
- Detailed order lines table with all product information

### Order Form
- Reactive forms with validation
- Dynamic order lines (add/remove)
- Real-time total calculations
- Field validation with error messages
- Support for both create and edit modes

## Technologies

- **Angular 21** - Modern web framework
- **TypeScript** - Type-safe development
- **Tailwind CSS 4** - Utility-first CSS framework
- **RxJS** - Reactive programming
- **Standalone Components** - Modern Angular architecture
