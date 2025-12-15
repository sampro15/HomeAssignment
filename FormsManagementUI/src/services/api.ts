import axios from 'axios';

// Direct connection to backend
const BASE_URL = 'http://localhost:5244';

const api = axios.create({
  baseURL: BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  withCredentials: false,
});

// Add request interceptor to attach JWT token
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Add response interceptor to handle errors
api.interceptors.response.use(
  (response) => response,
  (error) => {
    // Only redirect if we're not already on the login page
    if (error.response?.status === 401 && !window.location.pathname.includes('/login')) {
      localStorage.removeItem('token');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// Auth API
export const login = async (email: string, password: string) => {
  const response = await api.post('/auth/login', { email, password });
  return response.data;
};

export const register = async (email: string, password: string, confirmPassword: string, fullName: string) => {
  const response = await api.post('/auth/register', { email, password, confirmPassword, fullName });
  return response.data;
};

// Form Submission API
export const submitForm = async (formData: {
  field1: string;
  field2: string;
  field3?: string;
  field4?: string;
  field5?: string;
}) => {
  const response = await api.post('/forms/submit', formData);
  return response.data;
};

// Admin API
export const getAllSubmissions = async () => {
  const response = await api.get('/admin/submissions');
  return response.data;
};

export const getSubmissionById = async (id: number) => {
  const response = await api.get(`/admin/submissions/${id}`);
  return response.data;
};

export const deleteSubmission = async (id: number) => {
  const response = await api.delete(`/admin/submissions/${id}`);
  return response.data;
};

export const exportSubmissions = async () => {
  const response = await api.get('/admin/submissions/export', {
    responseType: 'blob',
  });
  
  // Create download link
  const url = window.URL.createObjectURL(new Blob([response.data]));
  const link = document.createElement('a');
  link.href = url;
  link.setAttribute('download', `submissions_${new Date().toISOString().split('T')[0]}.xlsx`);
  document.body.appendChild(link);
  link.click();
  link.remove();
  window.URL.revokeObjectURL(url);
};

export default api;

