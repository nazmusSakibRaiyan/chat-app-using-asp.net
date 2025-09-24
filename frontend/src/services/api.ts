import axios, { AxiosResponse, AxiosError } from 'axios';
import { 
  LoginRequest, 
  RegisterRequest, 
  AuthResponse, 
  User, 
  UpdateProfileRequest, 
  ChangePasswordRequest 
} from '../types';

const API_BASE_URL = process.env.REACT_APP_API_URL || 'http://localhost:5209/api';
const BASE_URL = API_BASE_URL.replace('/api', ''); // Remove /api for static files

// Helper function to get full image URL
export const getImageUrl = (relativePath: string | null | undefined): string | null => {
  if (!relativePath) return null;
  return relativePath.startsWith('http') ? relativePath : `${BASE_URL}${relativePath}`;
};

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

// Response interceptor to handle errors
api.interceptors.response.use(
  (response: AxiosResponse) => {
    return response;
  },
  (error: AxiosError) => {
    if (error.response?.status === 401) {
      // Token expired or invalid, clear storage and redirect to login
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

export const authService = {
  async login(data: LoginRequest): Promise<AuthResponse> {
    const response = await api.post<AuthResponse>('/auth/login', data);
    return response.data;
  },

  async register(data: RegisterRequest): Promise<AuthResponse> {
    const response = await api.post<AuthResponse>('/auth/register', data);
    return response.data;
  },

  async getCurrentUser(): Promise<User> {
    const response = await api.get<User>('/auth/me');
    return response.data;
  },

  async isUsernameAvailable(username: string): Promise<boolean> {
    const response = await api.get<{ available: boolean }>(`/auth/username-available/${username}`);
    return response.data.available;
  },

  async isEmailAvailable(email: string): Promise<boolean> {
    const response = await api.get<{ available: boolean }>(`/auth/email-available/${email}`);
    return response.data.available;
  },
};

export const userService = {
  async getUserProfile(id: number): Promise<User> {
    const response = await api.get<User>(`/userprofile/${id}`);
    return response.data;
  },

  async updateProfile(data: UpdateProfileRequest): Promise<User> {
    const response = await api.put<User>('/userprofile', data);
    return response.data;
  },

  async changePassword(data: ChangePasswordRequest): Promise<void> {
    await api.put('/userprofile/change-password', data);
  },

  async uploadProfilePicture(file: File): Promise<User> {
    const formData = new FormData();
    formData.append('profilePicture', file);
    
    const response = await api.post<User>('/userprofile/upload-picture', formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    });
    return response.data;
  },

  async deleteProfilePicture(): Promise<User> {
    const response = await api.delete<User>('/userprofile/delete-picture');
    return response.data;
  },
};

export default api;