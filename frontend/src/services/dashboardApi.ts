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
  uiTests: number;
  apiTests: number;
  totalExecutions: number;
  uiExecutions: number;
  apiExecutions: number;
  executionsToday: number;
  successExecutions: number;
  failedExecutions: number;
  successRate: number;
  timeline: TimelinePoint[];
  recentExecutions: RecentExecution[];
  testTypeStatistics: TestTypeStatistic[];
  systemStatistics: SystemStatistic[];
}

export interface PagedExecutionHistory {
  items: ExecutionHistoryItem[];
  totalCount: number;
  successCount: number;
  failedCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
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
  testType: string;
  status: string;
  startedAt: string;
  duration: number;
  errorMessage?: string;
}

export interface TestTypeStatistic {
  testType: string;
  totalTests: number;
  activeTests: number;
  totalExecutions: number;
  successExecutions: number;
  failedExecutions: number;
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

export interface ExecutionHistoryItem {
  id: number;
  testCaseId: number;
  testCaseName: string;
  systemName: string;
  testType: string;
  status: string;
  startedAt: string;
  finishedAt?: string;
  duration: number;
  totalSteps: number;
  successfulSteps: number;
  errorMessage?: string;
}

export const getStatistics = async (
  systemId?: number,
  testType?: string,
  status?: string,
  startDate?: string,
  endDate?: string
): Promise<DashboardStatistics> => {
  const params: any = {};
  if (systemId) params.systemId = systemId;
  if (testType) params.testType = testType;
  if (status) params.status = status;
  if (startDate) params.startDate = startDate;
  if (endDate) params.endDate = endDate;

  const response = await dashboardApi.get<DashboardStatistics>('/statistics', { params });
  return response.data;
};

export const getSystems = async (): Promise<SystemDto[]> => {
  const response = await dashboardApi.get<SystemDto[]>('/systems');
  return response.data;
};

export const getExecutions = async (params?: {
  systemId?: number;
  testType?: string;
  status?: string;
  search?: string;
  startDate?: string;
  endDate?: string;
  page?: number;
  pageSize?: number;
}): Promise<PagedExecutionHistory> => {
  const response = await dashboardApi.get<PagedExecutionHistory>('/executions', { params });
  return response.data;
};
