# School Management System - Frontend

A modern React-based frontend for the School Management System, built with Vite, TailwindCSS, and React Router.

## 🚀 Features

### **Authentication & Authorization**
- **JWT-based authentication** with automatic token management
- **Role-based access control** (Admin, Teacher, Student)
- **Protected routes** with automatic redirects
- **Persistent login state** with localStorage

### **Dashboard**
- **Real-time statistics** with beautiful cards
- **Quick action buttons** for common tasks
- **Responsive design** that works on all devices
- **Dark mode support** with theme toggle

### **Student Management**
- **Complete CRUD operations** for students
- **Advanced data table** with search, sort, and pagination
- **Modal forms** for adding/editing students
- **Class assignment** with dropdown selection
- **Status indicators** for active/inactive students

### **Attendance Management**
- **Visual attendance marking** with present/absent buttons
- **Bulk operations** (mark all present/absent)
- **Date selection** with calendar picker
- **Remarks field** for additional notes
- **Real-time status updates**

### **UI/UX Features**
- **Modern, responsive design** using TailwindCSS
- **Dark mode toggle** with persistent preference
- **Loading states** and error handling
- **Mobile-friendly** responsive layout
- **Accessible components** with proper ARIA labels
- **Smooth animations** and transitions

## 🛠️ Tech Stack

- **React 18** - Modern React with hooks
- **Vite** - Fast build tool and dev server
- **TailwindCSS** - Utility-first CSS framework
- **React Router** - Client-side routing
- **Axios** - HTTP client for API calls
- **Heroicons** - Beautiful SVG icons
- **Context API** - State management

## 📦 Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd school-management-frontend
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Start the development server**
   ```bash
   npm run dev
   ```

4. **Open your browser**
   Navigate to `http://localhost:5173`

## 🔧 Configuration

### **API Configuration**
The frontend is configured to connect to the backend API at `http://localhost:5000`. You can modify this in `src/services/api.js`:

```javascript
const API_BASE_URL = 'http://localhost:5000/api';
```

### **Environment Variables**
Create a `.env` file in the root directory:

```env
VITE_API_BASE_URL=http://localhost:5000/api
```

## 🎨 Design System

### **Colors**
- **Primary**: Blue (#3B82F6)
- **Success**: Green (#10B981)
- **Warning**: Yellow (#F59E0B)
- **Error**: Red (#EF4444)
- **Gray Scale**: Full range for light/dark modes

### **Components**
- **Buttons**: Primary, Secondary, Danger variants
- **Cards**: Consistent padding and shadows
- **Tables**: Sortable, searchable, paginated
- **Forms**: Input fields, selects, modals
- **Icons**: Heroicons integration

### **Dark Mode**
- **Automatic theme detection**
- **Manual toggle** in topbar
- **Persistent preference** storage
- **Smooth transitions** between themes

## 📱 Responsive Design

The application is fully responsive with breakpoints:
- **Mobile**: < 768px
- **Tablet**: 768px - 1024px
- **Desktop**: > 1024px

### **Mobile Features**
- **Collapsible sidebar** with overlay
- **Touch-friendly** buttons and inputs
- **Optimized layouts** for small screens
- **Gesture support** for common actions

## 🔐 Authentication Flow

1. **Login Page**: Email/password authentication
2. **Token Storage**: JWT stored in localStorage
3. **Route Protection**: Automatic redirects for unauthenticated users
4. **Token Refresh**: Automatic token validation on app load
5. **Logout**: Clear tokens and redirect to login

### **Demo Credentials**
```
Email: admin@school.com
Password: Admin123!
```

## 📊 Data Management

### **API Integration**
- **RESTful API calls** using Axios
- **Automatic error handling** with user-friendly messages
- **Loading states** for better UX
- **Optimistic updates** where appropriate

### **State Management**
- **Context API** for global state
- **Local state** for component-specific data
- **Form state** with controlled inputs
- **Loading and error states**

## 🧪 Testing

### **Manual Testing Checklist**
- [ ] Login/logout functionality
- [ ] Role-based navigation
- [ ] CRUD operations for students
- [ ] Attendance marking
- [ ] Dark mode toggle
- [ ] Mobile responsiveness
- [ ] Error handling
- [ ] Loading states

## 🚀 Deployment

### **Build for Production**
```bash
npm run build
```

### **Preview Production Build**
```bash
npm run preview
```

### **Deploy to Vercel**
1. Connect your GitHub repository
2. Set build command: `npm run build`
3. Set output directory: `dist`
4. Deploy!

## 📁 Project Structure

```
src/
├── components/
│   ├── Layout/
│   │   ├── DashboardLayout.jsx
│   │   ├── Sidebar.jsx
│   │   └── Topbar.jsx
│   └── UI/
│       └── DataTable.jsx
├── contexts/
│   ├── AuthContext.jsx
│   └── ThemeContext.jsx
├── pages/
│   ├── DashboardPage.jsx
│   ├── StudentsPage.jsx
│   ├── AttendancePage.jsx
│   ├── LoginPage.jsx
│   └── NotFoundPage.jsx
├── services/
│   └── api.js
├── App.jsx
├── main.jsx
└── index.css
```

## 🔧 Available Scripts

- `npm run dev` - Start development server
- `npm run build` - Build for production
- `npm run preview` - Preview production build
- `npm run lint` - Run ESLint
- `npm run lint:fix` - Fix ESLint errors

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License.

## 🆘 Support

If you encounter any issues:
1. Check the browser console for errors
2. Verify the backend API is running
3. Ensure all dependencies are installed
4. Check network connectivity

---

**Built with ❤️ using React, TailwindCSS, and Vite**
