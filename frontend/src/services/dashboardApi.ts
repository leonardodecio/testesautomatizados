import axios from 'axios';

const API_BASE_URL = 'http://localhost:5000/api';

const dashboardApi = axios.create({
  baseURL: `${API_BASE_URL}/dashboard`,
  headers: {
    'Content-Type': 'application/json',
  },
});

export interface DashboardStatistics {
  totalTests: number;
  activeTests: number;
  totalExecutions: number;
  executionsToday: number;
  successExecutions: number;
  failedExecutions: number;
  successRate: number;
  timeline: TimelinePoint[];
  recentExecutions: RecentExecution[];
  systemStatistics: SystemStatistic[];
}

export interface TimelinePoint {
  date: string;
  total: number;
  success: number;
  failed: number;
  successRate: number;
}

export interface RecentExecution {
  id: number;
  testCaseId: number;
  testCaseName: string;
  status: string;
  startedAt: string;
  duration: number;
  errorMessage?: string;
}

export interface SystemStatistic {
  systemId: number;
  systemName: string;
  testCount: number;
  activeTestCount: number;
}

export interface SystemDto {
  id: number;
  name: string;
  description?: string;
}

export const getStatistics = async (
  systemId?: number,
  startDate?: string,
  endDate?: string
): Promise<DashboardStatistics> => {
  const params: any = {};
  if (systemId) params.systemId = systemId;
  if (startDate) params.startDate = startDate;
  if (endDate) params.endDate = endDate;

  const response = await dashboardApi.get<DashboardStatistics>('/statistics', { params });
  return response.data;
};

export const getSystems = async (): Promise<SystemDto[]> => {
  const response = await dashboardApi.get<SystemDto[]>('/systems');
  return response.data;
};
