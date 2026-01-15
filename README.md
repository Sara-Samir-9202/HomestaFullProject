# 🏠 Homesta Website - Full Stack E-Commerce Platform

[![React](https://img.shields.io/badge/React-19-blue.svg)](https://reactjs.org/)
[![Vite](https://img.shields.io/badge/Vite-7-646CFF.svg)](https://vitejs.dev/)
[![Tailwind CSS](https://img.shields.io/badge/Tailwind-4.0-38B2AC.svg)](https://tailwindcss.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

## 🌳 Repository Architecture

Welcome to the **Homesta Website** project repository! This repository serves as the central hub for the entire Homesta e-commerce ecosystem.

This repository uses a **multi-branch architecture** to organize different components of the Homesta platform:

- **`main`** - Central documentation and project coordination
- **`frontend`** - React-based web application (complete frontend codebase)
- **`backend`** - ASP.NET Core API and business logic
- **`ui/ux`** - Design assets, prototypes, and style guides
- **`ai`** - AI/ML modules for recommendations and intelligent features

Each branch is linked to its respective component repository and maintains its own development history. This structure allows different teams to work independently while keeping everything under one unified project umbrella.

---

## 🏬 About Homesta

**Homesta** is a professional **Multi-Vendor E-commerce Ecosystem** architected for the premium home furniture market. It provides a robust, scalable marketplace where multiple independent vendors and stores can subscribe, establish their digital storefronts, and reach a global audience.

---

## 🏗️ Multi-Vendor Ecosystem

Homesta is designed from the ground up to support a diverse community of sellers:
- **Vendor Onboarding**: Streamlined subscription and registration process for new stores and independent furniture makers.
- **Independent Storefronts**: Each vendor manages their own dedicated brand presence within the platform.
- **Autonomous Inventory Control**: Sellers have exclusive control over their product listings, pricing strategies, and stock management.
- **Vendor-Specific Analytics**: Dedicated dashboards for sellers to monitor their unique order flows and customer engagement.

---

## ✨ Key Features

### 👤 User Experience
- **Interactive Home Page**: Dynamic hero sections, curated categories, and featured deals.
- **Product Discovery**: Advanced filtering by category, store, price range, and colors.
- **Seamless Shopping**: Cart management, wishlist functionality, and a streamlined checkout process.
- **Order Tracking**: Real-time status updates for active shipments.

### 🏪 Seller Dashboard
- **Inventory Management**: Effortlessly add, edit, and monitor products.
- **Order Handling**: Manage customer orders and view detailed sale analytics.
- **Store Profiles**: Customize store details and maintain a professional presence.

### 🛠 Administrative Control
- **Global Management**: Oversee all categories, subcategories, and platform-wide products.
- **Data Insights**: Complete visibility into user activities and order histories.
- **UI/UX Customization**: Manage the visual structure and hierarchy of the platform.

---

## 🚀 Tech Stack

- **Frontend Core**: [React 19](https://react.dev/) + [Vite](https://vitejs.dev/)
- **Styling**: [Tailwind CSS 4.0](https://tailwindcss.com/) + [Material UI](https://mui.com/)
- **State & Logic**: [React Hook Form](https://react-hook-form.com/) + [Zod](https://zod.dev/) (Validation)
- **Animations**: [Framer Motion](https://www.framer.com/motion/) + [Canvas Confetti](https://www.npmjs.com/package/canvas-confetti)
- **Networking**: [Axios](https://axios-http.com/) (REST API)
- **Routing**: [React Router 7](https://reactrouter.com/)
- **Icons**: [Lucide React](https://lucide.dev/) + [React Icons](https://react-icons.github.io/react-icons/)
- **Visuals**: [Swiper](https://swiperjs.com/) (Sliders)

---

## 🛠️ Getting Started

### Prerequisites

- [Node.js](https://nodejs.org/) (v18.x or higher)
- [npm](https://www.npmjs.com/) or [yarn](https://yarnpkg.com/)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/lamadarawsheh/HomestaFullProject.git
   cd HomestaFullProject
   ```

2. **Checkout the frontend branch**
   ```bash
   git checkout frontend
   ```

3. **Install dependencies**
   ```bash
   npm install
   ```

### Running Locally

To start the development server:
```bash
npm run dev
```
*The application should now be running at `http://localhost:5173`.*

### Setting up the Proxy Server
For development with the backend API, start the proxy:
```bash
npm run proxy
```

---

## 📁 Project Structure

```text
src/
├── assets/         # Static images and icons
├── components/     # Reusable UI components (SafeImage, Modals, etc.)
├── context/        # Global state management (AppContext)
├── layouts/        # Page layouts (Navbar, Sidebar)
├── lib/            # Configuration (Axios instances)
└── pages/          # Main application screens (Home, Admin, Shop, etc.)
```

---

## � Repository Structure & Branches

This repository serves as the central hub for the entire Homesta e-commerce ecosystem. To maintain a clean and modular workflow, the project is divided into specialized branches:

| Branch | Description | Tech Stack |
| :--- | :--- | :--- |
| **`main`** | Central documentation, project coordination, and orchestration. | Markdown, Configs |
| **`frontend`** | The client-side web application for customers and admins. | React 19 + Vite + Tailwind CSS |
| **`backend`** | The server-side API handling business logic and databases. | ASP.NET Core (C#) + SQL Server |
| **`ui/ux`** | Design assets, prototyping, and style guides. | Figma / CSS / Design Systems |
| **`ai`** | Artificial Intelligence modules (recommendations, chatbots, etc.). | Python / ML Models |

### Working with Branches

To work on a specific component, checkout the corresponding branch:
```bash
# For Frontend work
git checkout frontend

# For Backend work
git checkout backend

# For UI/UX work
git checkout ui/ux

# For AI work
git checkout ai
```

---

## 🤝 Contributing

1.  Switch to the relevant branch for your feature (`frontend`, `backend`, etc.).
2.  Create a feature branch (`git checkout -b feature/AmazingFeature`).
3.  Commit your changes (`git commit -m 'Add some AmazingFeature'`).
4.  Push to the branch (`git push origin feature/AmazingFeature`).
5.  Open a Pull Request.

---

## 📧 Support & Contact

For any questions, feedback, or support, please reach out to the development team:

- **Email**: [HomestaTeam@gmail.com](mailto:lama.ndarawsheh@gmail.com)
- **Support**: Open an issue on our [GitHub repository](https://github.com/lamadarawsheh/HomestaFullProject/issues)
- **Live Demo**: [https://homesta-website-v-1.vercel.app](https://homesta-website-v-1.vercel.app)

---

<p align="center">Made with ❤️ for beautiful homes by the Homesta Engineering Team</p>
