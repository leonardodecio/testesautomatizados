import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import Layout from './components/Layout';
import Dashboard from './pages/Dashboard';
import TestCaseList from './pages/TestCaseList';
import TestCaseBuilder from './pages/TestCaseBuilder';
import PageObjectDesigner from './pages/PageObjectDesigner';
import ExecutionHistory from './pages/ExecutionHistory';
import TestScenarioList from './pages/TestScenarioList';
import TestScenarioBuilder from './pages/TestScenarioBuilder';
import SystemList from './pages/SystemList';
import SystemForm from './pages/SystemForm';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      refetchOnWindowFocus: false,
      retry: 1,
      cacheTime: 0,
      staleTime: 0,
    },
  },
});

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <Router>
        <Routes>
          <Route path="/" element={<Layout />}>
            <Route index element={<Dashboard />} />
            <Route path="systems" element={<SystemList />} />
            <Route path="systems/new" element={<SystemForm />} />
            <Route path="systems/:id/edit" element={<SystemForm />} />
            <Route path="test-cases" element={<TestCaseList />} />
            <Route path="test-cases/new" element={<TestCaseBuilder />} />
            <Route path="test-cases/:id/edit" element={<TestCaseBuilder />} />
            <Route path="scenarios" element={<TestScenarioList />} />
            <Route path="scenarios/new" element={<TestScenarioBuilder />} />
            <Route path="scenarios/:id/edit" element={<TestScenarioBuilder />} />
            <Route path="page-objects" element={<PageObjectDesigner />} />
            <Route path="executions" element={<ExecutionHistory />} />
          </Route>
        </Routes>
      </Router>
    </QueryClientProvider>
  );
}

export default App;
