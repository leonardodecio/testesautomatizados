export interface TestCase {
  id: number
  name: string
  description: string
  systemId: number
  systemName?: string
  isActive: boolean
  isHeadless: boolean
  testType: 'UI' | 'API'
  createdAt: string
  updatedAt?: string
  steps: TestStep[]
  executions?: TestExecution[]
}

export interface TestStep {
  id: number
  testCaseId: number
  actionTypeId: number
  elementId?: number
  sequenceOrder: number
  parameters?: string
  description?: string
  actionType?: ActionType
  element?: Element
  lastResult?: StepResult
}

export interface ActionType {
  id: number
  code: string
  name: string
  description: string
}

export interface PageObject {
  id: number
  systemId: number
  name: string
  description: string
  urlPattern?: string
  elements: Element[]
}

export interface Element {
  id: number
  pageObjectId: number
  name: string
  description: string
  elementType: string
  strategies: SelectorStrategy[]
}

export interface SelectorStrategy {
  id: number
  elementId: number
  type: SelectorType
  value: string
  priority: number
}

export const SelectorType = {
  DataTestId: 1,
  Id: 2,
  Css: 3,
  XPath: 4,
  Text: 5,
} as const;

export type SelectorType = typeof SelectorType[keyof typeof SelectorType];

export const ExecutionMode = {
  Headed: 0,
  Headless: 1,
} as const;

export type ExecutionMode = typeof ExecutionMode[keyof typeof ExecutionMode];

export interface TestExecution {
  id: number
  testCaseId: number
  startedAt: string
  finishedAt?: string
  status: TestStatus
  executionMode: ExecutionMode
  browserType: string
  errorMessage?: string
  stepResults?: StepResult[]
}

export interface ExecutionHistoryItem {
  id: number
  testCaseId: number
  testCaseName: string
  systemName: string
  testType: 'UI' | 'API' | string
  status: string
  startedAt: string
  finishedAt?: string
  duration: number
  totalSteps: number
  successfulSteps: number
  errorMessage?: string
}

export interface StepResult {
  id: number
  testExecutionId: number
  testStepId: number
  status: TestStatus
  errorMessage?: string
  stackTrace?: string
  durationMs: number
  executedAt: string
  evidences?: Evidence[]
  testStep?: {
    description?: string
    sequenceOrder: number
  }
}

export interface Evidence {
  id: number
  stepResultId: number
  type: EvidenceType
  filePath?: string
  base64Data?: string
  capturedAt: string
}

export const EvidenceType = {
  Screenshot: 1,
  Log: 2,
  ApiRequest: 3,
} as const;

export type EvidenceType = typeof EvidenceType[keyof typeof EvidenceType];

export const TestStatus = {
  Pending: 1,
  Running: 2,
  Success: 3,
  Failed: 4,
} as const;

export type TestStatus = typeof TestStatus[keyof typeof TestStatus];

export interface CreateTestCaseRequest {
  name: string
  description: string
  systemId: number
  isHeadless?: boolean
  testType?: 'UI' | 'API'
}

export interface AddTestStepRequest {
  actionTypeId: number
  elementId?: number
  parametersJson?: string
  description?: string
}

export interface ExecuteTestRequest {
  mode: ExecutionMode
}

// Test Scenarios
export interface TestScenario {
  id: number
  name: string
  description: string
  systemId: number
  isActive: boolean
  createdAt: string
  updatedAt?: string
  testCasesCount: number
  testCases: TestScenarioTestCase[]
  lastExecution?: TestScenarioExecutionSummary
}

export interface TestScenarioTestCase {
  testCaseId: number
  testCaseName: string
  executionOrder: number
  lastExecutionStatus?: string
  steps: TestStepSummary[]
}

export interface TestStepSummary {
  id: number
  sequenceOrder: number
  description: string
  actionTypeName: string
  lastExecutionStatus?: string
  lastExecutionEvidenceBase64?: string
}

export interface TestScenarioExecution {
  id: number
  testScenarioId: number
  status: string
  startedAt?: string
  completedAt?: string
  errorMessage?: string
  executedTestCaseIds: number[]
}

export interface TestScenarioExecutionSummary {
  status: string
  startedAt?: string
  completedAt?: string
}

export interface CreateTestScenarioRequest {
  name: string
  description: string
  systemId: number
}

export interface UpdateTestScenarioRequest {
  name: string
  description: string
}

export interface AddTestCaseToScenarioRequest {
  testCaseId: number
  executionOrder?: number
}

export interface ReorderTestCasesRequest {
  orderedTestCaseIds: number[]
}
