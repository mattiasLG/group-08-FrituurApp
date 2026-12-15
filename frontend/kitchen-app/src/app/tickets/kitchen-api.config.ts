/**
 * Connection to the Kitchen (Tickets) backend.
 * The backend listens on port 8000 (see backend/Main/appsettings.json).
 * Set `useMockData` to true to work without a backend.
 */
export const KITCHEN_API = {
  baseUrl: 'http://localhost:8000/api/kitchen/tickets',
  useMockData: false,
  refreshMs: 10_000,
};
