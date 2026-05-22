import axios from 'axios';

const API_BASE_URL = 'http://localhost:5000/api';

export interface System {
  id: number;
  name: string;
  description: string;
  baseUrl?: string;
  environment?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
  testCaseCount: number;
  pageObjectCount: number;
}

export interface CreateSystemRequest {
  name: string;
  description?: string;
  baseUrl?: string;
  environment?: string;
}

export interface UpdateSystemRequest {
  name: string;
  description?: string;
  baseUrl?: string;
  environment?: string;
}

const systemApi = axios.create({
  baseURL: `${API_BASE_URL}/systems`,
  headers: {
    'Content-Type': 'application/json',
  },
});

export const getAll = async (): Promise<System[]> => {
  const response = await systemApi.get<System[]>('');
  return response.data;
};

export const getById = async (id: number): Promise<System> => {
  const response = await systemApi.get<System>(`/${id}`);
  return response.data;
};

export const create = async (request: CreateSystemRequest): Promise<System> => {
  const response = await systemApi.post<System>('', request);
  return response.data;
};

export const update = async (id: number, request: UpdateSystemRequest): Promise<System> => {
  const response = await systemApi.put<System>(`/${id}`, request);
  return response.data;
};

export const remove = async (id: number): Promise<void> => {
  await systemApi.delete(`/${id}`);
};

export const activate = async (id: number): Promise<void> => {
  await systemApi.patch(`/${id}/activate`);
};

export const deactivate = async (id: number): Promise<void> => {
  await systemApi.patch(`/${id}/deactivate`);
};

export default {
  getAll,
  getById,
  create,
  update,
  remove,
  activate,
  deactivate,
};
