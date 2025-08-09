import axios from 'axios';

const API_BASE_URL = 'http://localhost:5084/api';

// Create axios instance
const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Request interceptor to add auth token
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Response interceptor to handle auth errors
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// Auth API
export const authAPI = {
  login: (credentials) => api.post('/auth/login', credentials),
  register: (userData) => api.post('/auth/register', userData),
  createRole: (roleName) => api.post('/auth/create-role', roleName),
  assignRole: (userId, roleName) => api.post('/auth/assign-role', { userId, roleName }),
};

// Students API
export const studentsAPI = {
  getAll: () => api.get('/students'),
  getById: (id) => api.get(`/students/${id}`),
  create: (student) => api.post('/students', student),
  update: (id, student) => api.put(`/students/${id}`, student),
  delete: (id) => api.delete(`/students/${id}`),
  getByClass: (classId) => api.get(`/students/by-class/${classId}`),
};

// Teachers API
export const teachersAPI = {
  getAll: () => api.get('/teachers'),
  getById: (id) => api.get(`/teachers/${id}`),
  create: (teacher) => api.post('/teachers', teacher),
  update: (id, teacher) => api.put(`/teachers/${id}`, teacher),
  delete: (id) => api.delete(`/teachers/${id}`),
};

// Classes API
export const classesAPI = {
  getAll: () => api.get('/classes'),
  getById: (id) => api.get(`/classes/${id}`),
  create: (classData) => api.post('/classes', classData),
  update: (id, classData) => api.put(`/classes/${id}`, classData),
  delete: (id) => api.delete(`/classes/${id}`),
};

// Attendance API
export const attendanceAPI = {
  mark: (attendanceData) => api.post('/attendance/mark', attendanceData),
  getByClass: (classId, date) => api.get(`/attendance/class/${classId}`, { params: { date } }),
  getByStudent: (studentId, startDate, endDate) => 
    api.get(`/attendance/student/${studentId}`, { params: { startDate, endDate } }),
  getSummary: (classId, date) => api.get(`/attendance/summary/class/${classId}`, { params: { date } }),
};

// Timetables API
export const timetablesAPI = {
  getAll: () => api.get('/timetables'),
  getById: (id) => api.get(`/timetables/${id}`),
  getByClass: (classId) => api.get(`/timetables/class/${classId}`),
  create: (timetable) => api.post('/timetables', timetable),
  update: (id, timetable) => api.put(`/timetables/${id}`, timetable),
  delete: (id) => api.delete(`/timetables/${id}`),
};

// Dashboard API
export const dashboardAPI = {
  getStats: () => api.get('/dashboard/stats'),
  getAttendanceSummary: (date) => api.get('/dashboard/attendance-summary', { params: { date } }),
};

export default api;
